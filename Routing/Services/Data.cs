using ProductsWithRouting.Models;

namespace ProductsWithRouting.Services;

public class Data
{
    private readonly object gate = new();
    private readonly List<Product> products = Enumerable.Range(1, 6)
        .Select(i => new Product { Id = i, Name = $"Product{(i % 6) + 1}", Description = "ProductDescription" }).ToList();
    private int nextId = 7;

    public IReadOnlyList<User> Users { get; } = new List<User>
    {
        new() { Id = 1, Name = "UserAdmin", Email = "admin@example.com", Role = "admin" },
        new() { Id = 2, Name = "Guest", Email = "guest@example.com", Role = "guest" },
        new() { Id = 3, Name = "User", Email = "user1@example.com", Role = "user" },
        new() { Id = 4, Name = "User2", Email = "user2@example.com", Role = "user" }
    };

    private static Product Copy(Product p) => new() { Id = p.Id, Name = p.Name, Description = p.Description };

    public List<Product> List()
    {
        lock (gate) return products.Select(Copy).ToList();
    }

    public Product? Find(int id)
    {
        lock (gate)
        {
            var item = products.FirstOrDefault(p => p.Id == id);
            return item == null ? null : Copy(item);
        }
    }

    public void Add(Product product)
    {
        lock (gate)
        {
            var item = Copy(product);
            item.Id = nextId++;
            products.Add(item);
        }
    }

    public bool Edit(int id, Product product)
    {
        lock (gate)
        {
            var item = products.FirstOrDefault(p => p.Id == id);
            if (item == null) return false;
            item.Name = product.Name;
            item.Description = product.Description;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (gate) return products.RemoveAll(p => p.Id == id) > 0;
    }
}
