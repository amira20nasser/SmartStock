using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartStock.Application.Abstractions.Identity;
using SmartStock.Domain.Entities.Auth;
using System.Timers;

namespace SmartStock.Infrastructure.Services.Identity;

internal sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly RoleManager<IdentityRole> _roleManager = roleManager;
    public Task<List<ApplicationUser>> GetUsers() => _userManager.Users.ToListAsync();

    public Task<ApplicationUser?> FindByEmailAsync(string email) =>
        _userManager.FindByEmailAsync(email);

    public Task<ApplicationUser?> FindByIdAsync(string id) =>  _userManager.FindByIdAsync(id);

    public Task<bool> CheckPasswordAsync(ApplicationUser user, string password) => _userManager.CheckPasswordAsync(user, password);

    public async Task<IReadOnlyList<string>> GetRolesAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return [.. roles];
    }

    public async Task<IdentityResult> CreateUserAsync(ApplicationUser user,  string password)
    {
        var result = await _userManager.CreateAsync(user, password);
        return result;
    }

    public async Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role)
    {
        var result = await _userManager.AddToRoleAsync(user, role);
        return result;
    }

    public Task<bool> RoleExistsAsync(string roleName) => _roleManager.RoleExistsAsync(roleName);

    public Task<bool> IsInRoleAsync(ApplicationUser user, string roleName) => _userManager.IsInRoleAsync(user, roleName);

    public Task<IdentityResult> UpdateUserAsync(ApplicationUser user) => _userManager.UpdateAsync(user);

}
