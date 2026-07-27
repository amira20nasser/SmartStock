namespace SmartStock.Application.DTOs.Suppliers;

public sealed class SupplierResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Email { get; init; }
}
