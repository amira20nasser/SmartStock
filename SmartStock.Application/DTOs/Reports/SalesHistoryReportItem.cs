namespace SmartStock.Application.DTOs.Reports;

public sealed class SalesHistoryReportItem
{
    public Guid Id { get; init; }
    public DateTime Date { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public string WarehouseName { get; init; } = string.Empty;
    public string ProductName { get; init; } = string.Empty;
    public string ProductSku { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal SalePrice { get; init; }
    public decimal TotalAmount { get; init; }
}
