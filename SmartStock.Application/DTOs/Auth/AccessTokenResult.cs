namespace SmartStock.Application.DTOs.Auth;

public sealed class AccessTokenResult
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
