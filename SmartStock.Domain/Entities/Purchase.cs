namespace SmartStock.Domain.Entities;

public sealed class Purchase : BaseEntity<Guid>
{
    public Guid SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public DateTime Date { get; set; }
    public decimal TotalCost { get; set; }
    public ICollection<PurchaseItem> Items { get; set; } = new HashSet<PurchaseItem>();
}
