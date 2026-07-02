using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartStock.Domain.Entities.Auth;
using SmartStock.Infrastructure.Persistence.Data.Context;
using SmartStock.Infrastructure.Persistence.Seed;

namespace SmartStock.Infrastructure.Persistence.Data.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(
        SmartStockDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        await RoleSeeder.SeedAsync(roleManager);
        await UserSeeder.SeedAsync(userManager);
        //await DataSeeder.SeedAsync(context);
    }
}