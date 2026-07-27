using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class SaleByIdSpecification : Specification<Sale>
{
    public SaleByIdSpecification(Guid id)
    {
        Criteria = sale => sale.Id == id;
        AddInclude(sale => sale.Customer);
        AddInclude(sale => sale.Warehouse);
        AddInclude(sale => sale.Items);
    }
}
