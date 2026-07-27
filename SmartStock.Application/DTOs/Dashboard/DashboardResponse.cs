namespace SmartStock.Application.DTOs.Dashboard;

public sealed class DashboardResponse
{
    public int TotalProducts { get; init; }
    public decimal TotalStockValue { get; init; }
    public int LowStockAlertCount { get; init; }
    public IReadOnlyList<LowStockAlertDto> LowStockAlerts { get; init; } = [];
    public IReadOnlyList<RecentPurchaseDto> RecentPurchases { get; init; } = [];
    public IReadOnlyList<RecentSaleDto> RecentSales { get; init; } = [];
    public IReadOnlyList<WarehouseSummaryDto> WarehouseSummaries { get; init; } = [];
}
