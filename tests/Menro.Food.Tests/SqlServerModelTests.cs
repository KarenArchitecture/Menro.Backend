using Menro.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Menro.Food.Tests;

public class SqlServerModelTests
{
    [Fact]
    public void SqlServerModelCanGenerateSchemaAndTranslateMenuQuery()
    {
        using var db = new MenroDbContext(new DbContextOptionsBuilder<MenroDbContext>()
            .UseSqlServer("Server=localhost;Database=ModelOnly;Integrated Security=true").Options);
        // These provider operations compile the model without connecting to a database.
        var schema = db.Database.GenerateCreateScript();
        Assert.Contains("CREATE TABLE [Foods]", schema);
        Assert.Contains("CREATE TABLE [Orders]", schema);
        Assert.Contains("WHERE", db.Foods.Where(f => f.RestaurantId == 42).ToQueryString());
    }
}
