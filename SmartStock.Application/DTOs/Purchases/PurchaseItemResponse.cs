namespace SmartStock.Application.DTOs.Purchases;

public sealed class PurchaseItemResponse
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public string ProductSku { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal CostPrice { get; init; }
}
