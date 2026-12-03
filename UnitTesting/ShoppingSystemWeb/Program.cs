using Microsoft.EntityFrameworkCore;
using ShoppingSystemWeb.Data;
using ShoppingSystemWeb.Models;
using ShoppingSystemWeb.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ShoppingSystemWebContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ShoppingSystemWebContext")));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddControllersWithViews();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShoppingSystemWebContext>();
    await db.Database.EnsureCreatedAsync();
    await SeedData.InitializeAsync(db);
}

app.UseRequestLocalization("en-US");
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();