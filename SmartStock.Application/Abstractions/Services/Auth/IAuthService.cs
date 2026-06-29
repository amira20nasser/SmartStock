using SmartStock.Application.DTOs.Auth;

namespace SmartStock.Application.Abstractions.Services.Auth;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    Task<AuthResponse> LoginAsync(LoginRequest request);

    Task<AssignRoleResponse> AssignRoleAsync(AssignRoleRequest request);
}
