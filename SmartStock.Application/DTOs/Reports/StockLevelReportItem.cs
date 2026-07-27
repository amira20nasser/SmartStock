namespace SmartStock.Application.DTOs.Reports;

public sealed class StockLevelReportItem
{
    public string ProductName { get; init; } = string.Empty;
    public string ProductSku { get; init; } = string.Empty;
    public string? Category { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal CostPrice { get; init; }
    public decimal TotalValue { get; init; }
    public bool IsLowStock { get; init; }
}
