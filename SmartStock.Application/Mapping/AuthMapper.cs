using SmartStock.Application.Contracts.Auth;
using SmartStock.Domain.Entities;

namespace SmartStock.Application.Mapping;

internal static class AuthMapper
{
    public static AuthResponse ToAuthResponse(
        ApplicationUser user,
        TokenResult accessToken,
        RefreshTokenResult refreshToken,
        IReadOnlyList<string> roles) =>
        new()
        {
            Username = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            Roles = roles,
            Token = accessToken.Token,
            ExpiresAt = accessToken.ExpiresAt,
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiresAt = refreshToken.ExpiresAt
        };

    public static AssignRoleResponse ToAssignRoleResponse(
        ApplicationUser user,
        string roleName) =>
        new()
        {
            UserId = user.Id,
            UserName = user.UserName ?? string.Empty,
            AssignedRole = roleName
        };
}
