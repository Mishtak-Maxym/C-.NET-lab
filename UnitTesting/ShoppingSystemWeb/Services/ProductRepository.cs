using Microsoft.EntityFrameworkCore;
using ShoppingSystemWeb.Data;
using ShoppingSystemWeb.Models;

namespace ShoppingSystemWeb.Services;
public class ProductRepository(ShoppingSystemWebContext db) : IProductRepository
{
    public async Task<PaginatedList<Product>> ListAsync(int pageNumber, string? searchString)
    {
        var query = db.Product.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var term = searchString.Trim().ToLowerInvariant();
            query = query.Where(p => p.Title.ToLower().Contains(term) || p.Category.ToLower().Contains(term));
        }
        return await PaginatedList<Product>.CreateAsync(query.OrderBy(p => p.Id), pageNumber, 3);
    }

    public Task<Product?> FindAsync(int id) =>
        db.Product.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(Product product)
    {
        db.Product.Add(product);
        await db.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        var existing = await db.Product.FindAsync(id);
        if (existing == null) return false;
        existing.Title = product.Title;
        existing.ExpiredDate = product.ExpiredDate;
        existing.Category = product.Category;
        existing.Price = product.Price;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await db.Product.FindAsync(id);
        if (product == null) return false;
        db.Product.Remove(product);
        await db.SaveChangesAsync();
        return true;
    }
}