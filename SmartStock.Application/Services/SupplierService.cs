using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Suppliers;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class SupplierService(IUnitOfWork unitOfWork) : ISupplierService
{
    private readonly IGenericRepository<Supplier, Guid> _suppliers = unitOfWork.GetRepository<Supplier, Guid>();

    public async Task<SupplierResponse> CreateAsync(CreateSupplierRequest request, CancellationToken cancellationToken = default)
    {
        var supplier = new Supplier { Id = Guid.NewGuid() };
        Apply(supplier, request);
        await _suppliers.AddAsync(supplier, cancellationToken);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(supplier);
    }

    public async Task<SupplierResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        ToResponse(await FindAsync(id, cancellationToken));

    public async Task<IReadOnlyList<SupplierResponse>> ListAsync(string? search, CancellationToken cancellationToken = default)
    {
        var suppliers = await _suppliers.ListAsync(new SupplierSearchSpecification(search), cancellationToken);
        return suppliers.OrderBy(supplier => supplier.Name).Select(ToResponse).ToList();
    }

    public async Task<SupplierResponse> UpdateAsync(Guid id, UpdateSupplierRequest request, CancellationToken cancellationToken = default)
    {
        var supplier = await FindAsync(id, cancellationToken);
        Apply(supplier, request);
        _suppliers.Update(supplier);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(supplier);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var supplier = await FindAsync(id, cancellationToken);
        _suppliers.Remove(supplier);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Supplier> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _suppliers.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Supplier was not found.");

    private static void Apply(Supplier supplier, CreateSupplierRequest request)
    {
        supplier.Name = request.Name.Trim();
        supplier.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        supplier.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
    }

    private static SupplierResponse ToResponse(Supplier supplier) => new()
    {
        Id = supplier.Id,
        Name = supplier.Name,
        Phone = supplier.Phone,
        Email = supplier.Email
    };
}
