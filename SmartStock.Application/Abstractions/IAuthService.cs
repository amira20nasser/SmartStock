using SmartStock.Application.Common;
using SmartStock.Application.Contracts.Auth;

namespace SmartStock.Application.Abstractions;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(
        RegisterRequest request,
        string? ipAddress = null);

    Task<Result<AuthResponse>> LoginAsync(
        LoginRequest request,
        string? ipAddress = null);

    Task<Result<AuthResponse>> RefreshTokenAsync(
        RefreshTokenRequest request,
        string? ipAddress = null);

    Task<Result> RevokeTokenAsync(
        RevokeTokenRequest request,
        string? ipAddress = null);

    Task<Result<AssignRoleResponse>> AssignRoleAsync(AssignRoleRequest request);
}
