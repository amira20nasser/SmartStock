using AutoMapper;
using SmartStock.Application.Abstractions.Identity;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Constants;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Entities.Auth;
using SmartStock.Domain.Exceptions;
using System.Net;

namespace SmartStock.Application.Services.Auth;

public sealed class AuthService(
    IIdentityService identityService,
    IAccessTokenProvider jwtTokenService, 
    IRefreshTokenService refreshTokenService,
    IMapper mapper) : IAuthService
{
    
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await identityService.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            throw new ConflictException("Email is already exists.");

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        //var token = await jwtTokenService.GenerateAccessTokenAsync(user);

        var createResult = await identityService.CreateUserAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw new ValidationException(createResult.Errors.Select(error => error.Description));
        }

        var assignRoleResult = await identityService.AddToRoleAsync(user, Roles.User);
        if (!assignRoleResult.Succeeded)
        {
            throw new ValidationException(assignRoleResult.Errors.Select(error => error.Description));
        }

        var roles = await identityService.GetRolesAsync(user);
        var response = mapper.Map<AuthResponse>(user);
        //response.Token = token.Token;
        //response.ExpiresAt = token.ExpiresAt;
        response.Roles = roles;
        return response;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await identityService.FindByEmailAsync(request.Email);

        if (user is null || !await identityService.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedException("Invalid email or password.");
        
        var roles = await identityService.GetRolesAsync(user);
        var token = await jwtTokenService.GenerateAccessTokenAsync(user);
        var refreshToken = await refreshTokenService.CreateAsync(user.Id);

        var response = mapper.Map<AuthResponse>(user);
        response.Token = token.Token;
        response.ExpiresAt = token.ExpiresAt.ToLocalTime();
        response.Roles = roles;
        response.RefreshToken = refreshToken.Token;
        response.RefreshTokenExpiresAt = refreshToken.ExpiresAt.ToLocalTime();
        return response;
    }

    public async Task<AssignRoleResponse> AssignRoleAsync(AssignRoleRequest request)
    {
        var user = await identityService.FindByIdAsync(request.UserId) ?? throw new NotFoundException("User was not found.");

        if (!await identityService.RoleExistsAsync(request.RoleName))
            throw new NotFoundException("Role was not found.");

        if (await identityService.IsInRoleAsync(user, request.RoleName))
            throw new ConflictException($"User is already assigned to role '{request.RoleName}'.");

        var assignResult = await identityService.AddToRoleAsync(user, request.RoleName);
        if (!assignResult.Succeeded)
        {
            throw new ValidationException(assignResult.Errors.Select(error => error.Description));
        }

        var response = mapper.Map<AssignRoleResponse>(user);
        response.AssignedRole = request.RoleName;
        return response;
    }

    public async Task<RefreshTokenResponse> RefreshToken(RefreshTokenRequest request)
    {
        var validationResult = await refreshTokenService.ValidateAsync(request.Token);
        var user = await identityService.FindByIdAsync(validationResult.UserId) 
            ?? throw new UnauthorizedException("This User is unauthorized");
        var token = await jwtTokenService.GenerateAccessTokenAsync(user);

        string refreshToken = validationResult.RefreshToken;
        DateTime refreshTokenExpiresAt = validationResult.ExpiresAt;

        var remainingLifetime = validationResult.ExpiresAt - DateTime.UtcNow;
        if (remainingLifetime <= TimeSpan.FromDays(1))
        {
            await refreshTokenService.RevokeTokenAsync(validationResult.UserId,validationResult.RefreshToken);
            var newRefreshToken = await refreshTokenService.CreateAsync(validationResult.UserId);

            refreshToken = newRefreshToken.Token;
            refreshTokenExpiresAt = newRefreshToken.ExpiresAt;
        }


        return new RefreshTokenResponse
        {
            AccessToken = token.Token,
            AccessTokenExpiresAt = token.ExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshTokenExpiresAt,
        };
    }

    public async Task LogoutAsync(string userId , string refreshToken)
    {
        await refreshTokenService.RevokeTokenAsync(userId,refreshToken);

    }
}
