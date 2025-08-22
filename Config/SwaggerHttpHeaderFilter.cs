using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TestFreeSql.Config
{
    public class SwaggerHttpHeaderFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation.Parameters == null)
                operation.Parameters = new List<OpenApiParameter>();

            // 添加一个语言选项
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "Accept-Language",
                In = ParameterLocation.Header,
                Description = "Accept-Language",
                Required = true,
                // 默认值
                Schema = new OpenApiSchema
                {
                    Type = "string",
                    Default = new OpenApiString("zh-CN")
                }
            });

            var attrs = context.ApiDescription.CustomAttributes().Select(x => x.GetType()).ToList();
            var toAddTypes = new[]
            {
                typeof(AuthorizeAttribute),
            };
            //指定过滤器是否需要添加Header部
            if (attrs.Intersect(toAddTypes).Any() && !attrs.Contains(typeof(AllowAnonymousAttribute)))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Description = "JWT授权 直接在下框中输入Bearer {token}（注意两者之间是一个空格）",
                    Required = true
                });
            }
        }
    }
}
