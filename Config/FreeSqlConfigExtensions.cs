using FreeSql.Aop;
using NLog;
using TestFreeSql.Db;
using TestFreeSql.Tenant;

namespace TestFreeSql.Config;

public static class FreeSqlConfigExtensions
{
    
    /// <summary>
    ///     是否在控制台打印sql语句
    /// </summary>
    /// <returns></returns>
    public static IFreeSql ShowSql(this IFreeSql freeSql, bool showSql, Logger logger)
    {
        if (showSql)
        {
            logger.Info("已开启freeSql调试日志");
            freeSql.Aop.CurdBefore += (_, e) =>
            {
                var currentForeColor = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{e.Sql}\r\n");
                Console.ForegroundColor = currentForeColor;
            };
        }
        else
        {
            logger.Info("未开启freeSql调试日志");
        }

        return freeSql;
    }


    /// <summary>
    ///     添加租户过滤器
    /// </summary>
    /// <param name="freeSql"></param>
    /// <returns></returns>
    public static IFreeSql AddTenantFilter(this IFreeSql freeSql)
    {
        freeSql.GlobalFilter.ApplyIf<ITenant>(
            DbFilter.Tenant,
            () => TenantManager.Current > 0,
            a => a.TenantId == TenantManager.Current
        );

        freeSql.Aop.AuditValue += (_, e) =>
        {
            // 设置租户id
            if (TenantManager.Current > 0
                && e.Property.PropertyType == typeof(long)
                && e.Property.Name == "TenantId"
                && Convert.ToInt64(e.Value) == 0)
            {
                e.Value = TenantManager.Current;
            }
        };
        return freeSql;
    }
    

    /// <summary>
    ///     添加软删除过滤器
    /// </summary>
    /// <param name="freeSql"></param>
    /// <returns></returns>
    public static IFreeSql AddSoftDeleteFilter(this IFreeSql freeSql)
    {
        freeSql.GlobalFilter.ApplyIf<ISoftDelete>(
            DbFilter.SoftDelete,
            () => true,
            a => a.DeleteAt == 0
        );
        return freeSql;
    }

    /// <summary>
    ///     自动填充创建人、创建时间、更新人、更新时间 <br></br>
    ///     创建人需要entity实现 <see cref="ICreateBy" /> <br></br>
    ///     更新人需要entity实现 <see cref="IUpdateBy" />
    /// </summary>
    /// <param name="freeSql"></param>
    /// <returns></returns>
    public static IFreeSql AutoFillCreateUpdate(this IFreeSql freeSql)
    {
        // 自动填充创建/更新时间和人
        const string createDate = nameof(ICreateBy.CreateAt);
        const string createBy = nameof(ICreateBy.CreateBy);
        const string updateDate = nameof(IUpdateBy.UpdateAt);
        const string updateBy = nameof(IUpdateBy.UpdateBy);

        freeSql.Aop.AuditValue += (_, e) =>
        {
            e.Value = e.AuditValueType switch
            {
                // 插入操作
                AuditValueType.Insert => e.Property.Name switch
                {
                    createDate when e.Value == null || (DateTime)e.Value == DateTime.MinValue => DateTime.UtcNow,
                    createBy when e.Value == null || (long)e.Value == 0 => 1,
                    _ => e.Value
                },
                // 更新操作，每次更新都要重新赋值
                AuditValueType.Update => e.Property.Name switch
                {
                    updateDate => DateTime.UtcNow,
                    updateBy => 1,
                    _ => e.Value
                },
                _ => e.Value
            };
        };
        return freeSql;
    }
}