using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.Contracts.Auth;

public sealed class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
