namespace SmartStock.Application.DTOs.Stock;

public sealed class StockResponse
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string ProductSku { get; init; } = string.Empty;
    public Guid WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public int LowStockThreshold { get; init; }
    public bool IsLowStock { get; init; }
}
