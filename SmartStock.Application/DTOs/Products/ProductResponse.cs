namespace SmartStock.Application.DTOs.Products;

public sealed class ProductResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public string? Category { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal CostPrice { get; init; }
    public string UnitOfMeasure { get; init; } = string.Empty;
}
