using FreeSql.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TestFreeSql.Controllers;

[ApiExplorerSettings(GroupName = "测试FreeSql")]
[AllowAnonymous]
[Route("[controller]/[action]")]
public class TestFreeSqlController(IFreeSql freeSql) : ControllerBase
{

    [HttpGet]
    public async Task<TestFreeSqlTable2> Insert()
    {
        var data = new TestFreeSqlTable2
        {
            Item1 = 1,
            Item2 = 1,
            Table1Id = 1
        };
        await freeSql.Insert(data)
            .ExecuteAffrowsAsync();
        return data;
    }
    
    
    [HttpGet]
    public async Task<string> UpdateSetSource(int type)
    {
        var data = await freeSql.Select<TestFreeSqlTable2>()
            .FirstAsync();

        data.Item1 = Random.Shared.Next();
        Console.WriteLine($"type:{type}");
        if (type == 1)
        {
            await freeSql.Update<TestFreeSqlTable2>()
                .SetSource(data)
                .UpdateColumns(x => new
                {
                    x.Item1
                })
                .ExecuteAffrowsAsync();
        }
        else
        {
            await freeSql.Update<TestFreeSqlTable2>()
                .UpdateColumns(x => new
                {
                    x.Item1
                })
                .SetSource(data)
                .ExecuteAffrowsAsync();
        }

        return "ok";
    }
    
    
    
}


[Table(Name = "test_freesql2")]
public class TestFreeSqlTable2
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public long Id { get; set; }

    public long Table1Id { get; set; }


    public int Item1 { get; set; }

    public int Item2 { get; set; }

    [Column(CanInsert = false, CanUpdate = false, DbType = "int GENERATED ALWAYS AS ((Item1 + Item2)) STORED")]
    public int Item3 { get; set; }
}