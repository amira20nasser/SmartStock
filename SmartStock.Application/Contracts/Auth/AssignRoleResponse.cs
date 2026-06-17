namespace SmartStock.Application.Contracts.Auth;

public sealed class AssignRoleResponse
{
    public string UserId { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string AssignedRole { get; set; } = string.Empty;
}
