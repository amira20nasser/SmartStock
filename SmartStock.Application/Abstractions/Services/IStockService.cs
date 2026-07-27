using SmartStock.Application.DTOs.Stock;

namespace SmartStock.Application.Abstractions.Services;

public interface IStockService
{
    Task<IReadOnlyList<WarehouseStockResponse>> ListByWarehouseAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockResponse>> GetByWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<StockResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StockResponse> SetLowStockThresholdAsync(Guid id, SetLowStockThresholdRequest request, CancellationToken cancellationToken = default);
    Task<StockResponse> GetOrCreateStockAsync(Guid productId, Guid warehouseId, CancellationToken cancellationToken = default);
    Task AddStockAsync(Guid productId, Guid warehouseId, int quantity, CancellationToken cancellationToken = default);
    Task RemoveStockAsync(Guid productId, Guid warehouseId, int quantity, CancellationToken cancellationToken = default);
    Task<bool> HasSufficientStockAsync(Guid productId, Guid warehouseId, int quantity, CancellationToken cancellationToken = default);
}
