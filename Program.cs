using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Autofac;
using Autofac.Annotation;
using Autofac.Extensions.DependencyInjection;
using IGeekFan.AspNetCore.Knife4jUI;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi.Models;
using NLog.Extensions.Logging;
using TestFreeSql.Config;

namespace TestFreeSql;

public class Program
{
    private static List<string> _docNames = [];
    
    
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Logging.ClearProviders()
            .AddNLog();

        var config = builder.Configuration;

        // 配置autofac
        var aspf = new AutofacServiceProviderFactory(x => ConfigIoc(x, config));
        builder.Host.UseServiceProviderFactory(aspf);

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        GetDocNames(typeof(Program).Assembly);
        builder.Services.AddSwaggerGen(options =>
        {
            _docNames.ForEach(x =>
            {
                options.SwaggerDoc(x, new OpenApiInfo
                {
                    Title = $"{x}：接口文档",
                    Version = "v1"
                });
            });
            options.EnableAnnotations();
            options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
            {
                Description = "JWT授权 直接在下框中输入Bearer {token}（注意两者之间是一个空格）",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = JwtBearerDefaults.AuthenticationScheme
                        }
                    },
                    []
                }
            });
            options.OperationFilter<SwaggerHttpHeaderFilter>();
            options.CustomOperationIds(apiDesc =>
            {
                var controllerAction = apiDesc.ActionDescriptor as ControllerActionDescriptor;
                return controllerAction?.ControllerName + "-" + controllerAction?.ActionName;
            });
            // 使用全名解决类名冲突
            options.CustomSchemaIds(type => type.FullName);
        });

        builder.Services.Replace(ServiceDescriptor.Singleton<IControllerActivator, ServiceBasedControllerActivator>());

        builder.Services.AddHttpContextAccessor();
        
        builder.Services.Configure<ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });
        var mvcBuilder = builder.Services.AddControllers()
            .AddJsonOptions(ConfigJsonOpt);
        mvcBuilder.AddControllersAsServices();
        var app = builder.Build();

        // Configure the HTTP request pipeline.

        app.UseSwagger();
        app.UseKnife4UI(c =>
        {
            _docNames.Distinct().ToList().ForEach(docName =>
            {
                c.SwaggerEndpoint($"/{docName}/swagger.json", $"{docName}：接口文档");
            });
        });
        app.UseRouting();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseTenant();
        app.MapControllers();
        app.Run();
    }
    

    private static void ConfigIoc(ContainerBuilder builder, IConfiguration config)
    {
        var module = new AutofacAnnotationModule(typeof(Program).Assembly);
        module.SetDefaultAutofacScopeToSingleInstance();
        // 默认 Value注解从Configuration中获取
        module.SetDefaultValueResource(config);
        builder.RegisterModule(module);
    }

    private static void ConfigJsonOpt(JsonOptions x)
    {
        var opts = x.JsonSerializerOptions;
        opts.NumberHandling = JsonNumberHandling.AllowReadingFromString;
        // 数据格式原样输出
        opts.PropertyNamingPolicy = null;
        // 取消Unicode编码
        opts.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
        // 忽略空值
        opts.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
        // 允许额外符号
        opts.AllowTrailingCommas = true;
        // 反序列化过程中属性名称是否使用不区分大小写的比较
        opts.PropertyNameCaseInsensitive = true;
    }
    
    
    private static void GetDocNames(Assembly assembly)
    {
        var types = assembly.GetTypes().Where(x =>
            typeof(ControllerBase).IsAssignableFrom(x));
        var settingsAttributes = new List<ApiExplorerSettingsAttribute>();
        foreach (var type in types)
        {
            settingsAttributes.AddRange(type.GetCustomAttributes<ApiExplorerSettingsAttribute>());
        }

        var docNameList = settingsAttributes.Select(x => x.GroupName ?? "default").Distinct().ToList();
        _docNames = docNameList;
    }
    
}