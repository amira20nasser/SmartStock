namespace SmartStock.Application.DTOs.Warehouses;

public sealed class WarehouseResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string ManagerId { get; init; } = string.Empty;
}
