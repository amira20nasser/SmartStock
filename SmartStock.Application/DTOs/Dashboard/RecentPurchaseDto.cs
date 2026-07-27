namespace SmartStock.Application.DTOs.Dashboard;

public sealed class RecentPurchaseDto
{
    public Guid Id { get; init; }
    public string SupplierName { get; init; } = string.Empty;
    public string WarehouseName { get; init; } = string.Empty;
    public decimal TotalCost { get; init; }
    public DateTime Date { get; init; }
    public int ItemCount { get; init; }
}
