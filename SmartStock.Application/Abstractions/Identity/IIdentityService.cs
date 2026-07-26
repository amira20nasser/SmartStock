using Microsoft.AspNetCore.Identity;
using SmartStock.Domain.Entities.Auth;

namespace SmartStock.Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<ApplicationUser?> FindByEmailAsync(string email);

    Task<ApplicationUser?> FindByIdAsync(string id);

    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);

    Task<IReadOnlyList<string>> GetRolesAsync(ApplicationUser user);

    Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password);

    Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role);

    Task<bool> RoleExistsAsync(string roleName);

    Task<bool> IsInRoleAsync(ApplicationUser user, string roleName);
    Task<List<ApplicationUser>> GetUsers();
    Task<IdentityResult> UpdateUserAsync(ApplicationUser user);

}
