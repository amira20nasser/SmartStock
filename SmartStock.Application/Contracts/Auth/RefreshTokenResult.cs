namespace SmartStock.Application.Contracts.Auth;

public sealed class RefreshTokenResult
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
