using Microsoft.EntityFrameworkCore;
using TaskEFC.Data;

namespace TaskEFC;
public class Startup(IConfiguration configuration)
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllersWithViews();
        services.AddDbContext<ShoppingContext>(options =>
        {
            if (configuration["DatabaseProvider"] == "SqlServer")
                options.UseSqlServer(configuration.GetConnectionString("SqlServer"));
            else
                options.UseSqlite(configuration.GetConnectionString("SQLite"));
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment()) app.UseDeveloperExceptionPage();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseEndpoints(endpoints => endpoints.MapControllerRoute(
            "default", "{controller=Home}/{action=Index}/{id?}"));
    }
}