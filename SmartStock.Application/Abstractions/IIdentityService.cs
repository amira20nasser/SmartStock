using SmartStock.Application.Common;
using SmartStock.Application.Contracts.Auth;
using SmartStock.Domain.Entities;

namespace SmartStock.Application.Abstractions;

public interface IIdentityService
{
    Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<ApplicationUser?> FindByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<bool> CheckPasswordAsync(ApplicationUser user, string password, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    Task<IdentityOperationResult> CreateUserAsync(ApplicationUser user, string password, CancellationToken cancellationToken = default);

    Task<IdentityOperationResult> AddToRoleAsync(ApplicationUser user, string role, CancellationToken cancellationToken = default);

    Task<bool> RoleExistsAsync(string roleName, CancellationToken cancellationToken = default);

    Task<bool> IsInRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken = default);
}
