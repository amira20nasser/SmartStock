namespace SmartStock.Domain.Entities;

public sealed class PurchaseItem : BaseEntity<Guid>
{
    public Guid PurchaseId { get; set; }
    public Purchase Purchase { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal CostPrice { get; set; }
}
