using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Purchases;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class PurchaseService(IUnitOfWork unitOfWork, IStockService stockService) : IPurchaseService
{
    private readonly IGenericRepository<Purchase, Guid> _purchases = unitOfWork.GetRepository<Purchase, Guid>();
    private readonly IGenericRepository<Supplier, Guid> _suppliers = unitOfWork.GetRepository<Supplier, Guid>();

    public async Task<PurchaseResponse> CreateAsync(CreatePurchaseRequest request, CancellationToken cancellationToken = default)
    {
        var supplier = await _suppliers.GetByIdAsync(request.SupplierId, cancellationToken)
            ?? throw new NotFoundException("Supplier was not found.");

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                SupplierId = request.SupplierId,
                WarehouseId = request.WarehouseId,
                Date = request.Date,
                TotalCost = 0
            };

            foreach (var item in request.Items)
            {
                var purchaseItem = new PurchaseItem
                {
                    Id = Guid.NewGuid(),
                    PurchaseId = purchase.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    CostPrice = item.CostPrice
                };
                purchase.TotalCost += item.Quantity * item.CostPrice;
                purchase.Items.Add(purchaseItem);
            }

            await _purchases.AddAsync(purchase, cancellationToken);
            await unitOfWork.SaveChangesAsync();

            foreach (var item in request.Items)
            {
                await stockService.AddStockAsync(item.ProductId, request.WarehouseId, item.Quantity, cancellationToken);
            }

            await unitOfWork.CommitTransactionAsync(cancellationToken);
            return ToResponse(purchase, supplier.Name);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<PurchaseResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var purchase = await FindAsync(id, cancellationToken);
        return ToResponse(purchase, purchase.Supplier.Name);
    }

    public async Task<IReadOnlyList<PurchaseResponse>> ListAsync(Guid? warehouseId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var purchases = await _purchases.ListAsync(new PurchaseSearchSpecification(warehouseId, from, to), cancellationToken);
        return purchases
            .OrderByDescending(purchase => purchase.Date)
            .Select(purchase => ToResponse(purchase, purchase.Supplier.Name))
            .ToList();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var purchase = await FindAsync(id, cancellationToken);

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var item in purchase.Items)
            {
                await stockService.RemoveStockAsync(item.ProductId, purchase.WarehouseId, item.Quantity, cancellationToken);
            }

            _purchases.Remove(purchase);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private async Task<Purchase> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _purchases.FirstOrDefaultAsync(new PurchaseByIdSpecification(id), cancellationToken)
        ?? throw new NotFoundException("Purchase was not found.");

    private static PurchaseResponse ToResponse(Purchase purchase, string supplierName) => new()
    {
        Id = purchase.Id,
        SupplierId = purchase.SupplierId,
        SupplierName = supplierName,
        WarehouseId = purchase.WarehouseId,
        WarehouseName = purchase.Warehouse?.Name ?? string.Empty,
        Date = purchase.Date,
        TotalCost = purchase.TotalCost,
        Items = purchase.Items.Select(item => new PurchaseItemResponse
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.Product?.Name ?? string.Empty,
            ProductSku = item.Product?.Sku ?? string.Empty,
            Quantity = item.Quantity,
            CostPrice = item.CostPrice
        }).ToList()
    };
}
