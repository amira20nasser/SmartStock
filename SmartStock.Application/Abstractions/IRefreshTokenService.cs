using SmartStock.Application.Common;
using SmartStock.Application.Contracts.Auth;

namespace SmartStock.Application.Abstractions;

public interface IRefreshTokenService
{
    Task<RefreshTokenResult> CreateAsync(
        string userId,
        string? ipAddress = null);

    Task<Result<RefreshTokenRotationResult>> RotateAsync(
        string refreshToken,
        string? ipAddress = null);

    Task<Result> RevokeAsync(
        string refreshToken,
        string? ipAddress = null);

    Task RevokeAllUserTokensAsync(string userId, string? ipAddress);
}
