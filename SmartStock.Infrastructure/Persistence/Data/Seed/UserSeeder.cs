using Microsoft.AspNetCore.Identity;
using SmartStock.Domain.Constants;
using SmartStock.Domain.Entities.Auth;

namespace SmartStock.Infrastructure.Persistence.Data.Seed;

public static class UserSeeder
{
    public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
    {
        var adminEmail = "admin@stockflow.com";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Admin"
            };
      
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}