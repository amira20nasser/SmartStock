using Microsoft.AspNetCore.Identity;
using SmartStock.Application.Abstractions;
using SmartStock.Application.Common;
using SmartStock.Domain.Entities;

namespace SmartStock.Infrastructure.Identity;

internal sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _userManager.FindByEmailAsync(email);

    public Task<ApplicationUser?> FindByIdAsync(string id, CancellationToken cancellationToken = default) =>
        _userManager.FindByIdAsync(id);

    public Task<bool> CheckPasswordAsync(
        ApplicationUser user,
        string password,
        CancellationToken cancellationToken = default) =>
        _userManager.CheckPasswordAsync(user, password);

    public async Task<IReadOnlyList<string>> GetRolesAsync(
        ApplicationUser user,
        CancellationToken cancellationToken = default)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return roles.ToList();
    }

    public async Task<IdentityOperationResult> CreateUserAsync(
        ApplicationUser user,
        string password,
        CancellationToken cancellationToken = default)
    {
        var result = await _userManager.CreateAsync(user, password);
        return MapResult(result);
    }

    public async Task<IdentityOperationResult> AddToRoleAsync(
        ApplicationUser user,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _userManager.AddToRoleAsync(user, role);
        return MapResult(result);
    }

    public Task<bool> RoleExistsAsync(string roleName, CancellationToken cancellationToken = default) =>
        _roleManager.RoleExistsAsync(roleName);

    public Task<bool> IsInRoleAsync(
        ApplicationUser user,
        string roleName,
        CancellationToken cancellationToken = default) =>
        _userManager.IsInRoleAsync(user, roleName);

    private static IdentityOperationResult MapResult(IdentityResult result) =>
        result.Succeeded
            ? IdentityOperationResult.Success()
            : IdentityOperationResult.Failed(result.Errors.Select(error => error.Description));
}
