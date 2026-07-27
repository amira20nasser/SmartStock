namespace SmartStock.Application.DTOs.Purchases;

public sealed class PurchaseResponse
{
    public Guid Id { get; init; }
    public Guid SupplierId { get; init; }
    public string SupplierName { get; init; } = string.Empty;
    public Guid WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public decimal TotalCost { get; init; }
    public IReadOnlyList<PurchaseItemResponse> Items { get; init; } = [];
}
