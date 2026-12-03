using Microsoft.EntityFrameworkCore;
using TaskEFC.Data;

namespace TaskEFC;
public class Program
{
    public static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(web => web.UseStartup<Startup>()).Build();
        using (var scope = host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShoppingContext>();
            await db.Database.EnsureCreatedAsync();
            await SampleData.SeedAsync(db);
        }
        await host.RunAsync();
    }
}