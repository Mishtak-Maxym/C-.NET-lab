using ShoppingSystemWeb.Models;
namespace ShoppingSystemWeb.Services;
public interface IProductRepository
{
    Task<PaginatedList<Product>> ListAsync(int pageNumber, string? searchString);
    Task<Product?> FindAsync(int id);
    Task AddAsync(Product product);
    Task<bool> UpdateAsync(int id, Product product);
    Task<bool> DeleteAsync(int id);
}