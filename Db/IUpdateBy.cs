namespace TestFreeSql.Db;

/// <summary>
/// 更新者
/// </summary>
public interface IUpdateBy
{
    public long? UpdateBy { get; set; }


    public DateTime? UpdateAt { get; set; }
}