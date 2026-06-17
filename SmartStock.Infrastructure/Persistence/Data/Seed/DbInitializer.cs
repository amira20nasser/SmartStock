using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartStock.Domain.Entities;
using SmartStock.Infrastructure.Persistence.Data.Context;

namespace SmartStock.Infrastructure.Persistence.Seed;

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