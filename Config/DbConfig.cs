using Autofac.Annotation;
using FreeSql;
using MySqlConnector;
using NLog;

namespace TestFreeSql.Config;

[AutoConfiguration]
public class DbConfig
{
    private static readonly Logger Logger = LogManager.GetCurrentClassLogger();


    [Bean(AutofacScope = AutofacScope.SingleInstance)]
    public IFreeSql GetFreeSql()
    {
        const string url = "Server=127.0.0.1;Port=3306;UserID=root;Password=123@qwe!;Database=test;characterSet=UTF-8";
        // if (url is null)
        // {
        //     Logger.Error("数据库连接未配置");
        //     throw new Exception("数据库连接未配置");
        // }
        
        Logger.Info("创建Freesql实例");
        
        var builder = new MySqlConnectionStringBuilder(url)
        {
            Pooling = true,
            IgnoreCommandTransaction = true,
            DateTimeKind = MySqlDateTimeKind.Utc,
            TreatTinyAsBoolean = false,
            // 使用ado连接池的时候才会有效
            MinimumPoolSize = 5,
        };
        var fsql = new FreeSqlBuilder()
            .UseConnectionString(DataType.MySql, builder.ToString())
            .UseNoneCommandParameter(true)
            .UseAutoSyncStructure(true)
            .Build();
        fsql.UseJsonMap();
        fsql.ShowSql(true, Logger)
            .AddTenantFilter()
            .AddSoftDeleteFilter()
            .AutoFillCreateUpdate();
        return fsql;
    }
}