namespace SmartStock.Application.DTOs.Reports;

public sealed class PurchaseHistoryReportItem
{
    public Guid Id { get; init; }
    public DateTime Date { get; init; }
    public string SupplierName { get; init; } = string.Empty;
    public string WarehouseName { get; init; } = string.Empty;
    public string ProductName { get; init; } = string.Empty;
    public string ProductSku { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal CostPrice { get; init; }
    public decimal TotalCost { get; init; }
}
