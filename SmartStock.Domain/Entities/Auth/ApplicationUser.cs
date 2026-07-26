using Microsoft.AspNetCore.Identity;
using SmartStock.Domain.Enums;
using System.ComponentModel.DataAnnotations;
namespace SmartStock.Domain.Entities.Auth;
public class ApplicationUser : IdentityUser
{
    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    public string? ProfileImage { get; set; }

    public AccountStatus AccountStatus { get; set; } = AccountStatus.Pending;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new HashSet<RefreshToken>();
}
