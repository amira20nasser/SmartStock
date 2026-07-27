using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class PurchaseSearchSpecification : Specification<Purchase>
{
    public PurchaseSearchSpecification(Guid? warehouseId, DateTime? from, DateTime? to)
    {
        Criteria = purchase =>
            (!warehouseId.HasValue || purchase.WarehouseId == warehouseId.Value)
            && (!from.HasValue || purchase.Date >= from.Value)
            && (!to.HasValue || purchase.Date <= to.Value);

        AddInclude(purchase => purchase.Supplier);
        AddInclude(purchase => purchase.Warehouse);
        AddInclude(purchase => purchase.Items);
    }
}
