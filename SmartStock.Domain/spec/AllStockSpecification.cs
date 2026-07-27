using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class AllStockSpecification : Specification<Stock>
{
    public AllStockSpecification()
    {
        AddInclude(stock => stock.Product);
        AddInclude(stock => stock.Warehouse);
    }
}
