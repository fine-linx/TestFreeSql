namespace TestFreeSql.Db;

/// <summary>
/// 创建人
/// </summary>
public interface ICreateBy
{
    
    public long CreateBy { get; set; }


    public DateTime CreateAt { get; set; }
}