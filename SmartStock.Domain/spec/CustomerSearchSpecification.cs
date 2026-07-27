using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class CustomerSearchSpecification : Specification<Customer>
{
    public CustomerSearchSpecification(string? search)
    {
        var normalizedSearch = search?.Trim();

        Criteria = customer =>
            string.IsNullOrWhiteSpace(normalizedSearch)
            || customer.Name.Contains(normalizedSearch)
            || (customer.Phone != null && customer.Phone.Contains(normalizedSearch))
            || (customer.Email != null && customer.Email.Contains(normalizedSearch));
    }
}
