using SmartStock.Application.DTOs.Purchases;

namespace SmartStock.Application.Abstractions.Services;

public interface IPurchaseService
{
    Task<PurchaseResponse> CreateAsync(CreatePurchaseRequest request, CancellationToken cancellationToken = default);
    Task<PurchaseResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PurchaseResponse>> ListAsync(Guid? warehouseId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
