using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Products;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Exceptions;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class ProductService(IUnitOfWork unitOfWork) : IProductService
{
    private readonly IGenericRepository<Product, Guid> _products = unitOfWork.GetRepository<Product, Guid>();

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var sku = request.Sku.Trim();
        if (await _products.ExistsAsync(product => product.Sku == sku, cancellationToken))
            throw new ConflictException("A product with this SKU already exists.");

        var product = new Product { Id = Guid.NewGuid() };
        Apply(product, request);
        await _products.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(product);
    }

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        ToResponse(await FindAsync(id, cancellationToken));

    public async Task<IReadOnlyList<ProductResponse>> ListAsync(string? search, string? category, CancellationToken cancellationToken = default)
    {
        var products = await _products.ListAsync(new ProductSearchSpecification(search, category), cancellationToken);
        return products.OrderBy(product => product.Name).Select(ToResponse).ToList();
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await FindAsync(id, cancellationToken);
        var sku = request.Sku.Trim();
        if (!string.Equals(product.Sku, sku, StringComparison.OrdinalIgnoreCase)
            && await _products.ExistsAsync(candidate => candidate.Sku == sku, cancellationToken))
            throw new ConflictException("A product with this SKU already exists.");

        Apply(product, request);
        _products.Update(product);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await FindAsync(id, cancellationToken);
        _products.Remove(product);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Product> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _products.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Product was not found.");

    private static void Apply(Product product, CreateProductRequest request)
    {
        product.Name = request.Name.Trim();
        product.Sku = request.Sku.Trim();
        product.Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category.Trim();
        product.UnitPrice = request.UnitPrice;
        product.CostPrice = request.CostPrice;
        product.UnitOfMeasure = request.UnitOfMeasure.Trim();
    }

    private static ProductResponse ToResponse(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Sku = product.Sku,
        Category = product.Category,
        UnitPrice = product.UnitPrice,
        CostPrice = product.CostPrice,
        UnitOfMeasure = product.UnitOfMeasure
    };
}
