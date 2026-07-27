using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Reports;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class ReportService(IUnitOfWork unitOfWork) : IReportService
{
    private readonly IGenericRepository<Stock, Guid> _stocks = unitOfWork.GetRepository<Stock, Guid>();
    private readonly IGenericRepository<Sale, Guid> _sales = unitOfWork.GetRepository<Sale, Guid>();
    private readonly IGenericRepository<Purchase, Guid> _purchases = unitOfWork.GetRepository<Purchase, Guid>();

    public async Task<IReadOnlyList<StockLevelReportItem>> GetStockLevelsReportAsync(Guid? warehouseId, CancellationToken cancellationToken = default)
    {
        ISpecification<Stock> spec = warehouseId.HasValue
            ? new StockByWarehouseSpecification(warehouseId.Value)
            : new AllStockSpecification();

        var stocks = await _stocks.ListAsync(spec, cancellationToken);

        return stocks
            .OrderBy(stock => stock.Warehouse.Name).ThenBy(stock => stock.Product.Name)
            .Select(stock => new StockLevelReportItem
            {
                ProductName = stock.Product.Name,
                ProductSku = stock.Product.Sku,
                Category = stock.Product.Category,
                WarehouseName = stock.Warehouse.Name,
                Quantity = stock.Quantity,
                UnitPrice = stock.Product.UnitPrice,
                CostPrice = stock.Product.CostPrice,
                TotalValue = stock.Quantity * stock.Product.CostPrice,
                IsLowStock = stock.LowStockThreshold > 0 && stock.Quantity <= stock.LowStockThreshold
            })
            .ToList();
    }

    public async Task<IReadOnlyList<SalesHistoryReportItem>> GetSalesHistoryReportAsync(Guid? warehouseId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var sales = await _sales.ListAsync(new SaleSearchSpecification(warehouseId, from, to), cancellationToken);

        return sales
            .OrderByDescending(sale => sale.Date)
            .SelectMany(sale => sale.Items.Select(item => new SalesHistoryReportItem
            {
                Id = sale.Id,
                Date = sale.Date,
                CustomerName = sale.Customer?.Name ?? string.Empty,
                WarehouseName = sale.Warehouse?.Name ?? string.Empty,
                ProductName = item.Product?.Name ?? string.Empty,
                ProductSku = item.Product?.Sku ?? string.Empty,
                Quantity = item.Quantity,
                SalePrice = item.SalePrice,
                TotalAmount = item.Quantity * item.SalePrice
            }))
            .ToList();
    }

    public async Task<IReadOnlyList<PurchaseHistoryReportItem>> GetPurchaseHistoryReportAsync(Guid? warehouseId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var purchases = await _purchases.ListAsync(new PurchaseSearchSpecification(warehouseId, from, to), cancellationToken);

        return purchases
            .OrderByDescending(purchase => purchase.Date)
            .SelectMany(purchase => purchase.Items.Select(item => new PurchaseHistoryReportItem
            {
                Id = purchase.Id,
                Date = purchase.Date,
                SupplierName = purchase.Supplier?.Name ?? string.Empty,
                WarehouseName = purchase.Warehouse?.Name ?? string.Empty,
                ProductName = item.Product?.Name ?? string.Empty,
                ProductSku = item.Product?.Sku ?? string.Empty,
                Quantity = item.Quantity,
                CostPrice = item.CostPrice,
                TotalCost = item.Quantity * item.CostPrice
            }))
            .ToList();
    }
}
