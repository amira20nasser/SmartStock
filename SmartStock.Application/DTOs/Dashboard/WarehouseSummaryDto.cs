namespace SmartStock.Application.DTOs.Dashboard;

public sealed class WarehouseSummaryDto
{
    public Guid WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public int TotalProducts { get; init; }
    public int TotalQuantity { get; init; }
    public decimal TotalValue { get; init; }
}
