namespace SmartStock.Domain.Entities;

public sealed class Sale : BaseEntity<Guid>
{
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public DateTime Date { get; set; }
    public decimal TotalAmount { get; set; }
    public ICollection<SaleItem> Items { get; set; } = new HashSet<SaleItem>();
}
