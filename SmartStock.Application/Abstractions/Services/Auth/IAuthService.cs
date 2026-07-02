using SmartStock.Application.DTOs.Auth;

namespace SmartStock.Application.Abstractions.Services.Auth;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task LogoutAsync(string userId, string refreshToken);

    Task<AssignRoleResponse> AssignRoleAsync(AssignRoleRequest request);

    Task<RefreshTokenResponse> RefreshToken(RefreshTokenRequest request);
}
