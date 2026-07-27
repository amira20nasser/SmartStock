namespace SmartStock.Application.DTOs.Stock;

public sealed class WarehouseStockResponse
{
    public Guid WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public IReadOnlyList<StockResponse> Items { get; init; } = [];
}
