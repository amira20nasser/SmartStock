using SmartStock.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Auth;

public sealed class AssignRoleRequest
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [EnumDataType(typeof(Roles))]
    public Roles RoleName { get; set; } = default!;
}