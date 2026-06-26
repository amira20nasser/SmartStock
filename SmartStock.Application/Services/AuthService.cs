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
    private readonly IRefreshTokenService _refreshTokenService;

    public AuthService(
        IIdentityService identityService,
        IJwtTokenService jwtTokenService,
        IRefreshTokenService refreshTokenService)
    {
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request,string? ipAddress = null)
    {
        var existingUser = await _identityService.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Result<AuthResponse>.Failure(Error.Conflict("Email is already registered."));

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var createResult = await _identityService.CreateUserAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(
                Error.Validation(string.Join(", ", createResult.Errors)));
        }

        var assignRoleResult = await _identityService.AddToRoleAsync(user, Roles.User);
        if (!assignRoleResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(
                Error.Failure(string.Join(", ", assignRoleResult.Errors)));
        }

        return await BuildAuthResponseAsync(user, ipAddress);
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request,string? ipAddress = null)
    {
        var user = await _identityService.FindByEmailAsync(request.Email);

        if (user is null || !await _identityService.CheckPasswordAsync(user, request.Password))
            return Result<AuthResponse>.Failure(Error.Unauthorized("Invalid email or password."));

        return await BuildAuthResponseAsync(user, ipAddress);
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(
        RefreshTokenRequest request,
        string? ipAddress = null)
    {
        var rotationResult = await _refreshTokenService.RotateAsync(
            request.RefreshToken,
            ipAddress);

        if (rotationResult.IsFailure)
            return Result<AuthResponse>.Failure(rotationResult.Error!);

        var user = await _identityService.FindByIdAsync(rotationResult.Value!.UserId);
        if (user is null)
            return Result<AuthResponse>.Failure(Error.Unauthorized("Invalid refresh token."));

        var roles = await _identityService.GetRolesAsync(user);
        var accessToken = await _jwtTokenService.GenerateTokenAsync(user);

        return Result<AuthResponse>.Success(
            AuthMapper.ToAuthResponse(user, accessToken, rotationResult.Value.NewRefreshToken, roles));
    }

    public async Task<Result> RevokeTokenAsync(
        RevokeTokenRequest request,
        string? ipAddress = null)
    {
        return await _refreshTokenService.RevokeAsync(
            request.RefreshToken,
            ipAddress);
    }

    public async Task<Result<AssignRoleResponse>> AssignRoleAsync(
        AssignRoleRequest request)
    {
        var user = await _identityService.FindByIdAsync(request.UserId);
        if (user is null)
            return Result<AssignRoleResponse>.Failure(Error.NotFound("User was not found."));

        if (!await _identityService.RoleExistsAsync(request.RoleName))
            return Result<AssignRoleResponse>.Failure(Error.NotFound("Role was not found."));

        if (await _identityService.IsInRoleAsync(user, request.RoleName))
            return Result<AssignRoleResponse>.Failure(Error.Conflict($"User is already assigned to role '{request.RoleName}'."));

        var assignResult = await _identityService.AddToRoleAsync(user, request.RoleName);
        if (!assignResult.Succeeded)
        {
            return Result<AssignRoleResponse>.Failure(
                Error.Validation(string.Join(", ", assignResult.Errors)));
        }

        return Result<AssignRoleResponse>.Success(
            AuthMapper.ToAssignRoleResponse(user, request.RoleName));
    }

    private async Task<Result<AuthResponse>> BuildAuthResponseAsync(
        ApplicationUser user,
        string? ipAddress)
    {
        var roles = await _identityService.GetRolesAsync(user);
        var accessToken = await _jwtTokenService.GenerateTokenAsync(user);
        await _refreshTokenService.RevokeAllUserTokensAsync(user.Id, ipAddress);
        var refreshToken = await _refreshTokenService.CreateAsync(user.Id, ipAddress);

        return Result<AuthResponse>.Success(
            AuthMapper.ToAuthResponse(user, accessToken, refreshToken, roles));
    }
}
