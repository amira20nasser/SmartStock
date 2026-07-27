namespace SmartStock.Domain.Entities;

public sealed class Supplier : BaseEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
}
