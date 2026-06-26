namespace SmartStock.Application.Contracts.Auth;

public sealed class RefreshTokenRotationResult
{
    public string UserId { get; set; } = string.Empty;

    public RefreshTokenResult NewRefreshToken { get; set; } = null!;
}
