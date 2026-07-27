using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class SupplierSearchSpecification : Specification<Supplier>
{
    public SupplierSearchSpecification(string? search)
    {
        var normalizedSearch = search?.Trim();

        Criteria = supplier =>
            string.IsNullOrWhiteSpace(normalizedSearch)
            || supplier.Name.Contains(normalizedSearch)
            || (supplier.Phone != null && supplier.Phone.Contains(normalizedSearch))
            || (supplier.Email != null && supplier.Email.Contains(normalizedSearch));
    }
}
