using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class SaleSearchSpecification : Specification<Sale>
{
    public SaleSearchSpecification(Guid? warehouseId, DateTime? from, DateTime? to)
    {
        Criteria = sale =>
            (!warehouseId.HasValue || sale.WarehouseId == warehouseId.Value)
            && (!from.HasValue || sale.Date >= from.Value)
            && (!to.HasValue || sale.Date <= to.Value);

        AddInclude(sale => sale.Customer);
        AddInclude(sale => sale.Warehouse);
        AddInclude(sale => sale.Items);
    }
}
