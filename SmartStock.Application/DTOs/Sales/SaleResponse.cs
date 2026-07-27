namespace SmartStock.Application.DTOs.Sales;

public sealed class SaleResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public Guid WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public decimal TotalAmount { get; init; }
    public IReadOnlyList<SaleItemResponse> Items { get; init; } = [];
}
