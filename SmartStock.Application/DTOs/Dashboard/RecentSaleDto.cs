namespace SmartStock.Application.DTOs.Dashboard;

public sealed class RecentSaleDto
{
    public Guid Id { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public string WarehouseName { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public DateTime Date { get; init; }
    public int ItemCount { get; init; }
}
