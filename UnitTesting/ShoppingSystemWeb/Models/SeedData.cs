using Microsoft.EntityFrameworkCore;
using ShoppingSystemWeb.Data;

namespace ShoppingSystemWeb.Models;
public static class SeedData
{
    public static async Task InitializeAsync(ShoppingSystemWebContext db)
    {
        if (await db.Product.AnyAsync()) return;
        db.Product.AddRange(
            new Product { Title = "Oat cakes", ExpiredDate = DateTime.Today.AddDays(90), Category = "Grocery", Price = 48.60m },
            new Product { Title = "Fresh milk", ExpiredDate = DateTime.Today.AddDays(7), Category = "Milk food", Price = 25.20m },
            new Product { Title = "Butter", ExpiredDate = DateTime.Today.AddDays(30), Category = "Milk food", Price = 30.80m },
            new Product { Title = "Cheese", ExpiredDate = DateTime.Today.AddDays(21), Category = "Milk food", Price = 40.50m });
        await db.SaveChangesAsync();
    }
}