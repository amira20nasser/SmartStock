using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class PurchaseByIdSpecification : Specification<Purchase>
{
    public PurchaseByIdSpecification(Guid id)
    {
        Criteria = purchase => purchase.Id == id;
        AddInclude(purchase => purchase.Supplier);
        AddInclude(purchase => purchase.Warehouse);
        AddInclude(purchase => purchase.Items);
    }
}
