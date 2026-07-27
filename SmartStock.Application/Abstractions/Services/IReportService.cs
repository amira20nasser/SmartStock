using SmartStock.Application.DTOs.Reports;

namespace SmartStock.Application.Abstractions.Services;

public interface IReportService
{
    Task<IReadOnlyList<StockLevelReportItem>> GetStockLevelsReportAsync(Guid? warehouseId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SalesHistoryReportItem>> GetSalesHistoryReportAsync(Guid? warehouseId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PurchaseHistoryReportItem>> GetPurchaseHistoryReportAsync(Guid? warehouseId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
}
