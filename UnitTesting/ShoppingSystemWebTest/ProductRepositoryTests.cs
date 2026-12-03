using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ShoppingSystemWeb.Data;
using ShoppingSystemWeb.Models;
using ShoppingSystemWeb.Services;
using Xunit;

namespace ShoppingSystemWebTest;

// Each test has its own relational SQLite database. The connection stays open
// while fresh DbContext instances verify that changes are actually persisted.
public class ProductRepositoryTests : IAsyncLifetime
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private DbContextOptions<ShoppingSystemWebContext> options = null!;

    public async Task InitializeAsync()
    {
        await connection.OpenAsync();
        options = new DbContextOptionsBuilder<ShoppingSystemWebContext>().UseSqlite(connection).Options;
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();
    }
    public async Task DisposeAsync() => await connection.DisposeAsync();
    private ShoppingSystemWebContext NewContext() => new(options);
    private static Product Item(string title = "Oat cakes", string category = "Grocery", decimal price = 48.60m) =>
        new() { Title=title, Category=category, Price=price, ExpiredDate=new DateTime(2027,1,1) };

    private async Task<int> Insert(Product product)
    {
        await using var db = NewContext();
        await new ProductRepository(db).AddAsync(product);
        return product.Id;
    }

    [Fact]
    public async Task Create_PersistsProductAndAssignsId()
    {
        var id = await Insert(Item());
        Assert.True(id > 0);
        await using var db = NewContext();
        var stored = await db.Product.SingleAsync();
        Assert.Equal(id, stored.Id);
        Assert.Equal("Oat cakes", stored.Title);
        Assert.Equal(48.60m, stored.Price);
    }

    [Fact]
    public async Task Read_ReturnsStoredProduct()
    {
        var id = await Insert(Item());
        await using var db = NewContext();
        var result = await new ProductRepository(db).FindAsync(id);
        Assert.NotNull(result);
        Assert.Equal("Grocery", result.Category);
        Assert.Equal(new DateTime(2027,1,1), result.ExpiredDate);
    }

    [Fact]
    public async Task Read_MissingProduct_ReturnsNull()
    {
        await using var db = NewContext();
        Assert.Null(await new ProductRepository(db).FindAsync(999));
    }

    [Fact]
    public async Task Update_ChangesAllFieldsAndPersists()
    {
        var id = await Insert(Item());
        await using (var db = NewContext())
        {
            var changed = Item("New title", "Other", 75.25m);
            changed.ExpiredDate = new DateTime(2027,2,1);
            Assert.True(await new ProductRepository(db).UpdateAsync(id, changed));
        }
        await using var check = NewContext();
        var stored = await check.Product.SingleAsync();
        Assert.Equal(id, stored.Id);
        Assert.Equal("New title", stored.Title);
        Assert.Equal("Other", stored.Category);
        Assert.Equal(75.25m, stored.Price);
        Assert.Equal(new DateTime(2027,2,1), stored.ExpiredDate);
    }

    [Fact]
    public async Task Update_MissingProduct_DoesNotInsert()
    {
        await using var db = NewContext();
        Assert.False(await new ProductRepository(db).UpdateAsync(999, Item()));
        Assert.Empty(await db.Product.ToListAsync());
    }

    [Fact]
    public async Task Delete_RemovesStoredProduct()
    {
        var id = await Insert(Item());
        await using (var db = NewContext())
            Assert.True(await new ProductRepository(db).DeleteAsync(id));
        await using var check = NewContext();
        Assert.Empty(await check.Product.ToListAsync());
    }

    [Fact]
    public async Task Delete_MissingProduct_ReturnsFalse()
    {
        await using var db = NewContext();
        Assert.False(await new ProductRepository(db).DeleteAsync(999));
    }

    [Fact]
    public async Task Search_FiltersTitleAndCategory()
    {
        await Insert(Item("Fresh milk", "Dairy"));
        await Insert(Item("Cheese", "Dairy"));
        await Insert(Item("Oat cakes", "Grocery"));
        await using var db = NewContext();
        var repo = new ProductRepository(db);
        Assert.Single(await repo.ListAsync(1, "MILK"));
        Assert.Equal(2, (await repo.ListAsync(1, "dairy")).Count);
        Assert.Empty(await repo.ListAsync(1, "missing"));
    }

    [Fact]
    public async Task Pagination_ReturnsThreeItemsPerPage()
    {
        for (int i=1; i<=5; i++) await Insert(Item("Product " + i));
        await using var db = NewContext();
        var repo = new ProductRepository(db);
        var first = await repo.ListAsync(1, null);
        var second = await repo.ListAsync(2, null);
        Assert.Equal(3, first.Count);
        Assert.Equal(2, second.Count);
        Assert.Equal(2, first.TotalPages);
        Assert.False(first.HasPreviousPage);
        Assert.True(first.HasNextPage);
        Assert.True(second.HasPreviousPage);
        Assert.False(second.HasNextPage);
        Assert.Empty(first.Select(p=>p.Id).Intersect(second.Select(p=>p.Id)));
    }

    [Fact]
    public async Task Pagination_ClampsInvalidPageNumbers()
    {
        await Insert(Item());
        await using var db = NewContext();
        var repo = new ProductRepository(db);
        Assert.Equal(1, (await repo.ListAsync(-4, null)).PageIndex);
        Assert.Equal(1, (await repo.ListAsync(999, null)).PageIndex);
    }
}