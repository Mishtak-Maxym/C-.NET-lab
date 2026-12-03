using Microsoft.EntityFrameworkCore;
using ShoppingSystemWeb.Models;
namespace ShoppingSystemWeb.Data;
public class ShoppingSystemWebContext(DbContextOptions<ShoppingSystemWebContext> options) : DbContext(options)
{
    public DbSet<Product> Product => Set<Product>();
}