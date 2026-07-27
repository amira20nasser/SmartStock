using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Stock;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class StockService(IUnitOfWork unitOfWork) : IStockService
{
    private readonly IGenericRepository<Stock, Guid> _stocks = unitOfWork.GetRepository<Stock, Guid>();

    public async Task<IReadOnlyList<WarehouseStockResponse>> ListByWarehouseAsync(CancellationToken cancellationToken = default)
    {
        var stocks = await _stocks.ListAsync(new AllStockSpecification(), cancellationToken);
        return stocks
            .GroupBy(stock => stock.WarehouseId)
            .Select(group => new WarehouseStockResponse
            {
                WarehouseId = group.Key,
                WarehouseName = group.First().Warehouse.Name,
                Items = group.Select(ToResponse).ToList()
            })
            .OrderBy(wh => wh.WarehouseName)
            .ToList();
    }

    public async Task<IReadOnlyList<StockResponse>> GetByWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        var stocks = await _stocks.ListAsync(new StockByWarehouseSpecification(warehouseId), cancellationToken);
        return stocks.OrderBy(stock => stock.Product.Name).Select(ToResponse).ToList();
    }

    public async Task<StockResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        ToResponse(await FindAsync(id, cancellationToken));

    public async Task<StockResponse> SetLowStockThresholdAsync(Guid id, SetLowStockThresholdRequest request, CancellationToken cancellationToken = default)
    {
        var stock = await FindAsync(id, cancellationToken);
        stock.LowStockThreshold = request.LowStockThreshold;
        _stocks.Update(stock);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(stock);
    }

    public async Task<StockResponse> GetOrCreateStockAsync(Guid productId, Guid warehouseId, CancellationToken cancellationToken = default)
    {
        var stock = await _stocks.FirstOrDefaultAsync(
            new StockByProductAndWarehouseSpecification(productId, warehouseId), cancellationToken);

        if (stock is null)
        {
            stock = new Stock
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = 0
            };
            await _stocks.AddAsync(stock, cancellationToken);
            await unitOfWork.SaveChangesAsync();
        }

        return ToResponse(stock);
    }

    public async Task AddStockAsync(Guid productId, Guid warehouseId, int quantity, CancellationToken cancellationToken = default)
    {
        var stock = await _stocks.FirstOrDefaultAsync(
            new StockByProductAndWarehouseSpecification(productId, warehouseId), cancellationToken);

        if (stock is null)
        {
            stock = new Stock
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = quantity
            };
            await _stocks.AddAsync(stock, cancellationToken);
        }
        else
        {
            stock.Quantity += quantity;
            _stocks.Update(stock);
        }

        await unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveStockAsync(Guid productId, Guid warehouseId, int quantity, CancellationToken cancellationToken = default)
    {
        var stock = await _stocks.FirstOrDefaultAsync(
            new StockByProductAndWarehouseSpecification(productId, warehouseId), cancellationToken)
            ?? throw new NotFoundException("Stock record was not found.");

        if (stock.Quantity < quantity)
            throw new ValidationException($"Insufficient stock. Available: {stock.Quantity}, Requested: {quantity}.");

        stock.Quantity -= quantity;
        _stocks.Update(stock);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> HasSufficientStockAsync(Guid productId, Guid warehouseId, int quantity, CancellationToken cancellationToken = default)
    {
        var stock = await _stocks.FirstOrDefaultAsync(
            new StockByProductAndWarehouseSpecification(productId, warehouseId), cancellationToken);
        return stock is not null && stock.Quantity >= quantity;
    }

    private async Task<Stock> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _stocks.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Stock record was not found.");

    private static StockResponse ToResponse(Stock stock) => new()
    {
        Id = stock.Id,
        ProductId = stock.ProductId,
        ProductName = stock.Product.Name,
        ProductSku = stock.Product.Sku,
        WarehouseId = stock.WarehouseId,
        WarehouseName = stock.Warehouse.Name,
        Quantity = stock.Quantity,
        LowStockThreshold = stock.LowStockThreshold,
        IsLowStock = stock.LowStockThreshold > 0 && stock.Quantity <= stock.LowStockThreshold
    };
}
