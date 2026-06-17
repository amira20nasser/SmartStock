using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.Contracts.Auth;

public sealed class AssignRoleRequest
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string RoleName { get; set; } = string.Empty;
}
