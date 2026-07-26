using SmartStock.Domain.Entities;

namespace SmartStock.Domain.spec;

public sealed class ProductSearchSpecification : Specification<Product>
{
    public ProductSearchSpecification(string? search, string? category)
    {
        var normalizedSearch = search?.Trim();
        var normalizedCategory = category?.Trim();

        Criteria = product =>
            (string.IsNullOrWhiteSpace(normalizedSearch)
                || product.Name.Contains(normalizedSearch)
                || product.Sku.Contains(normalizedSearch))
            && (string.IsNullOrWhiteSpace(normalizedCategory) || product.Category == normalizedCategory);
    }
}
