using Microsoft.AspNetCore.Identity;
using SmartStock.Domain.Entities.Auth;
using SmartStock.Infrastructure.Persistence.Data.Context;
using SmartStock.Infrastructure.Persistence.Data.Seed;

namespace SmartStock.Extensions
{
    public static class AppSeedExtensions
    {
        public static async Task SeedDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var services = scope.ServiceProvider;

            var context = services.GetRequiredService<SmartStockDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            await DbInitializer.SeedAsync(context, userManager, roleManager);
        }
    }
}
