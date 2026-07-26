using Microsoft.AspNetCore.Identity;
using SmartStock.Domain.Constants;

namespace SmartStock.Infrastructure.Persistence.Seed;

public static class RoleSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles =
        {
            Roles.Admin,
            Roles.WarehouseManager,
            Roles.WarehouseStaff,
            Roles.User,
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
