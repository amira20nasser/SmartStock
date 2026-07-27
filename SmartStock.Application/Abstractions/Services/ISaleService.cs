using SmartStock.Application.DTOs.Sales;

namespace SmartStock.Application.Abstractions.Services;

public interface ISaleService
{
    Task<SaleResponse> CreateAsync(CreateSaleRequest request, CancellationToken cancellationToken = default);
    Task<SaleResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SaleResponse>> ListAsync(Guid? warehouseId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
