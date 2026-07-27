using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class StockByWarehouseSpecification : Specification<Stock>
{
    public StockByWarehouseSpecification(Guid warehouseId)
    {
        Criteria = stock => stock.WarehouseId == warehouseId;
        AddInclude(stock => stock.Product);
        AddInclude(stock => stock.Warehouse);
    }
}
