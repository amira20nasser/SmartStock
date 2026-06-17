namespace SmartStock.Application.Contracts.Auth;

public sealed class TokenResult
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
