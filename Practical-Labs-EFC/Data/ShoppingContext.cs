using Microsoft.EntityFrameworkCore;
using TaskEFC.Models;
namespace TaskEFC.Data;
public class ShoppingContext(DbContextOptions<ShoppingContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supermarket> Supermarkets => Set<Supermarket>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetails> OrderDetails => Set<OrderDetails>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Customer>().Property(x => x.FirstName).HasColumnName("fname");
        b.Entity<Customer>().Property(x => x.LastName).HasColumnName("lname");
        b.Entity<Order>().Property(x => x.CustomerId).HasColumnName("customer_id");
        b.Entity<Order>().Property(x => x.SupermarketId).HasColumnName("supermarket_id");
        b.Entity<Order>().Property(x => x.OrderDate).HasColumnName("order_date");
        b.Entity<OrderDetails>().Property(x => x.OrderId).HasColumnName("order_id");
        b.Entity<OrderDetails>().Property(x => x.ProductId).HasColumnName("product_id");
        b.Entity<Order>().HasOne(x => x.Customer).WithMany(x => x.Orders).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Order>().HasOne(x => x.Supermarket).WithMany(x => x.Orders).HasForeignKey(x => x.SupermarketId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<OrderDetails>().HasOne(x => x.Product).WithMany(x => x.OrderDetails).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<OrderDetails>().HasOne(x => x.Order).WithMany(x => x.OrderDetails).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<OrderDetails>().HasIndex(x => new { x.OrderId, x.ProductId }).IsUnique();
    }
}