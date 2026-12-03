using ProductsValidation.Models;

namespace ProductsValidation.Services;

public class Data
{
    private readonly object gate = new();
    private int nextId = 7;
    private readonly List<Product> products = new()
    {
        new() { Id = 1, Name = "Teddy bear", Description = "Teddy bear soft toy", Type = Product.Category.Toy, Price = 350 },
        new() { Id = 2, Name = "Laptop", Description = "Laptop for study", Type = Product.Category.Technique, Price = 24000 },
        new() { Id = 3, Name = "T-shirt", Description = "T-shirt cotton", Type = Product.Category.Clothes, Price = 450 },
        new() { Id = 4, Name = "Bicycle", Description = "Bicycle city model", Type = Product.Category.Transport, Price = 8500 },
        new() { Id = 5, Name = "Puzzle", Description = "Puzzle 500 pieces", Type = Product.Category.Toy, Price = 200 },
        new() { Id = 6, Name = "Phone", Description = "Phone with charger", Type = Product.Category.Technique, Price = 12000 }
    };
    private readonly List<User> users = new()
    {
        new() { Id = 1, Name = "UserAdmin", Email = "admin@example.com", Role = "admin" },
        new() { Id = 2, Name = "Guest", Email = "guest@example.com", Role = "guest" },
        new() { Id = 3, Name = "User", Email = "user@example.com", Role = "user" }
    };
    private static Product Copy(Product p) => new() { Id = p.Id, Name = p.Name, Description = p.Description, Type = p.Type, Price = p.Price };
    private static User CopyUser(User u) => new() { Id = u.Id, Name = u.Name, Email = u.Email, Role = u.Role };

    public List<Product> Products()
    {
        lock (gate) return products.Select(Copy).ToList();
    }
    public Product? Find(int id)
    {
        lock (gate)
        {
            var p = products.Find(p => p.Id == id);
            return p == null ? null : Copy(p);
        }
    }
    public int Add(Product p)
    {
        lock (gate)
        {
            var copy = Copy(p);
            copy.Id = nextId++;
            products.Add(copy);
            return copy.Id;
        }
    }
    public bool Edit(int id, Product p)
    {
        lock (gate)
        {
            int index = products.FindIndex(x => x.Id == id);
            if (index < 0) return false;
            var copy = Copy(p);
            copy.Id = id;
            products[index] = copy;
            return true;
        }
    }
    public bool Delete(int id)
    {
        lock (gate) return products.RemoveAll(p => p.Id == id) != 0;
    }
    public List<PriceEdit> Prices(Product.Category category)
    {
        lock (gate) return products.Where(p => p.Type == category)
            .Select(p => new PriceEdit { Id = p.Id, Name = p.Name, Price = p.Price }).ToList();
    }
    public bool UpdatePrices(Product.Category category, List<PriceEdit> rows)
    {
        lock (gate)
        {
            var chosen = products.Where(p => p.Type == category).ToList();
            if (rows.Count != chosen.Count || rows.Select(r => r.Id).Distinct().Count() != rows.Count ||
                rows.Any(r => r.Price < 0 || r.Price > 100000) ||
                !chosen.Select(p => p.Id).ToHashSet().SetEquals(rows.Select(r => r.Id))) return false;
            var values = rows.ToDictionary(r => r.Id, r => r.Price);
            foreach (var p in chosen) p.Price = values[p.Id];
            return true;
        }
    }
    public List<User> Users()
    {
        lock (gate) return users.Select(CopyUser).ToList();
    }
    public User? FindUser(int id)
    {
        lock (gate)
        {
            var u = users.Find(u => u.Id == id);
            return u == null ? null : CopyUser(u);
        }
    }
    public bool AddUser(User u)
    {
        lock (gate)
        {
            if (users.Any(x => x.Id == u.Id)) return false;
            users.Add(CopyUser(u));
            return true;
        }
    }
}
