namespace TestFreeSql.Db;

public interface ISoftDelete
{
    /// <summary>
    /// utc时间戳
    /// </summary>
    public long DeleteAt { get; set; }
}