using Microsoft.EntityFrameworkCore;
using TaskEFC.Models;
namespace TaskEFC.Data;
public static class SampleData
{
    public static async Task SeedAsync(ShoppingContext db)
    {
        if (await db.Products.AnyAsync() || await db.Customers.AnyAsync() || await db.Supermarkets.AnyAsync()) return;
        var products = new Product[] {
            new() { Name="Bread", Price=25 }, new() { Name="Milk", Price=42 },
            new() { Name="Banana", Price=65 }, new() { Name="Butter", Price=90 },
            new() { Name="Cola", Price=35 }, new() { Name="Cheese", Price=160 }
        };
        var customers = new Customer[] {
            new() { FirstName="Ostap", LastName="Bender", Address="Rio de Zhmerinka", Discount=0 },
            new() { FirstName="Shura", LastName="Balaganov", Address="Odessa", Discount=5 },
            new() { FirstName="Adam", LastName="Kozlevych", Address="Chernomorsk", Discount=0 },
            new() { FirstName="Zosya", LastName="Sinitsina", Address="Chernomorsk", Discount=10 },
            new() { FirstName="Semiuel", LastName="Panikovskyi", Address="Chernomorsk", Discount=0 },
            new() { FirstName="Madam", LastName="Gritsatsuieva", Address="Ensk", Discount=0 }
        };
        var markets = new Supermarket[] {
            new() { Name="Billa", Address="Odessa" }, new() { Name="Big Pocket", Address="Lviv" },
            new() { Name="Wellmart", Address="Chernivtsi, Rus'ka" }, new() { Name="Silpo", Address="Kyiv" },
            new() { Name="ATB", Address="Chernivtsi" }, new() { Name="Metro", Address="Lviv" },
            new() { Name="Furshet", Address="Odessa" }
        };
        db.AddRange(products); db.AddRange(customers); db.AddRange(markets);
        db.Orders.Add(new Order { Customer=customers[1], Supermarket=markets[0], OrderDate=DateTime.Today,
            OrderDetails=new List<OrderDetails> {
                new() { Product=products[2], Quantity=1 }, new() { Product=products[3], Quantity=2 }, new() { Product=products[4], Quantity=1 }
            } });
        await db.SaveChangesAsync();
    }
}