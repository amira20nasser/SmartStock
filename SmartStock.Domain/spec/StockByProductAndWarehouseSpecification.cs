using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class StockByProductAndWarehouseSpecification : Specification<Stock>
{
    public StockByProductAndWarehouseSpecification(Guid productId, Guid warehouseId)
    {
        Criteria = stock => stock.ProductId == productId && stock.WarehouseId == warehouseId;
        AddInclude(stock => stock.Product);
        AddInclude(stock => stock.Warehouse);
    }
}
