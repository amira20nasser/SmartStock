using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Dashboard;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class DashboardService(
    IUnitOfWork unitOfWork,
    IProductService productService,
    IStockService stockService,
    IPurchaseService purchaseService,
    ISaleService saleService,
    IWarehouseService warehouseService) : IDashboardService
{
    private readonly IGenericRepository<Stock, Guid> _stocks = unitOfWork.GetRepository<Stock, Guid>();

    public async Task<DashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var products = await productService.ListAsync(null, null, cancellationToken);
        var warehouseStock = await stockService.ListByWarehouseAsync(cancellationToken);
        var recentPurchases = await purchaseService.ListAsync(null, null, null, cancellationToken);
        var recentSales = await saleService.ListAsync(null, null, null, cancellationToken);
        var warehouses = await warehouseService.ListAsync(cancellationToken);

        var allStock = warehouseStock.SelectMany(wh => wh.Items).ToList();
        var lowStockAlerts = allStock
            .Where(stock => stock.IsLowStock)
            .Select(stock => new LowStockAlertDto
            {
                StockId = stock.Id,
                ProductId = stock.ProductId,
                ProductName = stock.ProductName,
                ProductSku = stock.ProductSku,
                WarehouseId = stock.WarehouseId,
                WarehouseName = stock.WarehouseName,
                CurrentQuantity = stock.Quantity,
                Threshold = stock.LowStockThreshold
            })
            .ToList();

        var totalStockValue = allStock.Sum(stock => stock.Quantity * (products.FirstOrDefault(p => p.Id == stock.ProductId)?.CostPrice ?? 0));

        var warehouseSummaries = warehouseStock.Select(wh =>
        {
            var warehouseProducts = products.ToList();
            var totalValue = wh.Items.Sum(item =>
                item.Quantity * (warehouseProducts.FirstOrDefault(p => p.Id == item.ProductId)?.CostPrice ?? 0));
            return new WarehouseSummaryDto
            {
                WarehouseId = wh.WarehouseId,
                WarehouseName = wh.WarehouseName,
                TotalProducts = wh.Items.Count,
                TotalQuantity = wh.Items.Sum(item => item.Quantity),
                TotalValue = totalValue
            };
        }).ToList();

        return new DashboardResponse
        {
            TotalProducts = products.Count,
            TotalStockValue = totalStockValue,
            LowStockAlertCount = lowStockAlerts.Count,
            LowStockAlerts = lowStockAlerts,
            RecentPurchases = recentPurchases.Take(10).Select(p => new RecentPurchaseDto
            {
                Id = p.Id,
                SupplierName = p.SupplierName,
                WarehouseName = p.WarehouseName,
                TotalCost = p.TotalCost,
                Date = p.Date,
                ItemCount = p.Items.Count
            }).ToList(),
            RecentSales = recentSales.Take(10).Select(s => new RecentSaleDto
            {
                Id = s.Id,
                CustomerName = s.CustomerName,
                WarehouseName = s.WarehouseName,
                TotalAmount = s.TotalAmount,
                Date = s.Date,
                ItemCount = s.Items.Count
            }).ToList(),
            WarehouseSummaries = warehouseSummaries
        };
    }
}
