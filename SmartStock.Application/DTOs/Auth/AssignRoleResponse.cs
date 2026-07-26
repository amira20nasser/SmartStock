namespace SmartStock.Application.DTOs.Auth;

public sealed class AssignRoleResponse
{
    public string UserId { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string AssignedRole { get; set; } = string.Empty;
}
