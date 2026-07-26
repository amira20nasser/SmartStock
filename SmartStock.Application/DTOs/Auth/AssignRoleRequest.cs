using SmartStock.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Auth;

public sealed class AssignRoleRequest
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string RoleName { get; set; } = string.Empty;
}