using SmartStock.Application.Common;
using SmartStock.Application.Contracts.Auth;
using SmartStock.Domain.Entities;

namespace SmartStock.Application.Abstractions;

public interface IIdentityService
{
    Task<ApplicationUser?> FindByEmailAsync(string email);

    Task<ApplicationUser?> FindByIdAsync(string id);

    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);

    Task<IReadOnlyList<string>> GetRolesAsync(ApplicationUser user);

    Task<IdentityOperationResult> CreateUserAsync(ApplicationUser user, string password);

    Task<IdentityOperationResult> AddToRoleAsync(ApplicationUser user, string role);

    Task<bool> RoleExistsAsync(string roleName);

    Task<bool> IsInRoleAsync(ApplicationUser user, string roleName);
}
