namespace SmartStock.Application.DTOs.Dashboard;

public sealed class LowStockAlertDto
{
    public Guid StockId { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string ProductSku { get; init; } = string.Empty;
    public Guid WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public int CurrentQuantity { get; init; }
    public int Threshold { get; init; }
}
