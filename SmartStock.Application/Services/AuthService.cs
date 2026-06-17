using SmartStock.Application.Abstractions;
using SmartStock.Application.Common;
using SmartStock.Application.Contracts.Auth;
using SmartStock.Application.Mapping;
using SmartStock.Domain.Constants;
using SmartStock.Domain.Entities;

namespace SmartStock.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(IIdentityService identityService, IJwtTokenService jwtTokenService)
    {
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await _identityService.FindByEmailAsync(request.Email, cancellationToken);
        if (existingUser is not null)
            return Result<AuthResponse>.Failure(Error.Conflict("Email is already registered."));

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var createResult = await _identityService.CreateUserAsync(user, request.Password, cancellationToken);
        if (!createResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(
                Error.Validation(string.Join(", ", createResult.Errors)));
        }

        var assignRoleResult = await _identityService.AddToRoleAsync(user, Roles.User, cancellationToken);
        if (!assignRoleResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(
                Error.Failure(string.Join(", ", assignRoleResult.Errors)));
        }

        var roles = await _identityService.GetRolesAsync(user, cancellationToken);
        var token = await _jwtTokenService.GenerateTokenAsync(user, cancellationToken);

        return Result<AuthResponse>.Success(AuthMapper.ToAuthResponse(user, token, roles));
    }

    public async Task<Result<AuthResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await _identityService.FindByEmailAsync(request.Email, cancellationToken);

        if (user is null || !await _identityService.CheckPasswordAsync(user, request.Password, cancellationToken))
            return Result<AuthResponse>.Failure(Error.Unauthorized("Invalid email or password."));

        var roles = await _identityService.GetRolesAsync(user, cancellationToken);
        var token = await _jwtTokenService.GenerateTokenAsync(user, cancellationToken);

        return Result<AuthResponse>.Success(AuthMapper.ToAuthResponse(user, token, roles));
    }

    public async Task<Result<AssignRoleResponse>> AssignRoleAsync(
        AssignRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await _identityService.FindByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<AssignRoleResponse>.Failure(Error.NotFound("User was not found."));

        if (!await _identityService.RoleExistsAsync(request.RoleName, cancellationToken))
            return Result<AssignRoleResponse>.Failure(Error.NotFound("Role was not found."));

        if (await _identityService.IsInRoleAsync(user, request.RoleName, cancellationToken))
            return Result<AssignRoleResponse>.Failure(Error.Conflict($"User is already assigned to role '{request.RoleName}'."));

        var assignResult = await _identityService.AddToRoleAsync(user, request.RoleName, cancellationToken);
        if (!assignResult.Succeeded)
        {
            return Result<AssignRoleResponse>.Failure(
                Error.Validation(string.Join(", ", assignResult.Errors)));
        }

        return Result<AssignRoleResponse>.Success(
            AuthMapper.ToAssignRoleResponse(user, request.RoleName));
    }
}
