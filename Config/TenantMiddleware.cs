using TestFreeSql.Tenant;

namespace TestFreeSql.Config;

public class TenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // var loginUser = SecurityUtil.GetCurLoginUser();
            // if (loginUser is not null)
            // {
                // TenantManager.Current = loginUser.TenantId;
            // }
            TenantManager.Current = 1;
            await next(context);
        }
        finally
        {
            TenantManager.Current = 0;
        }
    }
}

public static class TenantExtensions
{
    public static IApplicationBuilder UseTenant(this IApplicationBuilder app)
    {
        app.UseMiddleware<TenantMiddleware>();
        return app;
    }
}