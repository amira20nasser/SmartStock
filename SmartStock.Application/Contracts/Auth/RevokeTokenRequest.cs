using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.Contracts.Auth;

public sealed class RevokeTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
