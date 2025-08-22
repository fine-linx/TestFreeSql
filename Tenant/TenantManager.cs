namespace TestFreeSql.Tenant;

public class TenantManager
{
    private static readonly AsyncLocal<long> TenantId = new();

    public static long Current
    {
        get => TenantId.Value;
        set => TenantId.Value = value;
    }
}