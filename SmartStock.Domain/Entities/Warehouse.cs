using SmartStock.Domain.Entities.Auth;
namespace SmartStock.Domain.Entities;

public sealed class Warehouse : BaseEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ManagerId { get; set; } = string.Empty;
    public ApplicationUser Manager { get; set; } = null!;
}
