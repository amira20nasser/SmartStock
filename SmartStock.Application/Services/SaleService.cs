using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Sales;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class SaleService(IUnitOfWork unitOfWork, IStockService stockService) : ISaleService
{
    private readonly IGenericRepository<Sale, Guid> _sales = unitOfWork.GetRepository<Sale, Guid>();
    private readonly IGenericRepository<Customer, Guid> _customers = unitOfWork.GetRepository<Customer, Guid>();

    public async Task<SaleResponse> CreateAsync(CreateSaleRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await _customers.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new NotFoundException("Customer was not found.");

        foreach (var item in request.Items)
        {
            if (!await stockService.HasSufficientStockAsync(item.ProductId, request.WarehouseId, item.Quantity, cancellationToken))
                throw new ValidationException($"Insufficient stock for product {item.ProductId} in the selected warehouse.");
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var sale = new Sale
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                WarehouseId = request.WarehouseId,
                Date = request.Date,
                TotalAmount = 0
            };

            foreach (var item in request.Items)
            {
                var saleItem = new SaleItem
                {
                    Id = Guid.NewGuid(),
                    SaleId = sale.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                };
                sale.TotalAmount += item.Quantity * item.SalePrice;
                sale.Items.Add(saleItem);
            }

            await _sales.AddAsync(sale, cancellationToken);
            await unitOfWork.SaveChangesAsync();

            foreach (var item in request.Items)
            {
                await stockService.RemoveStockAsync(item.ProductId, request.WarehouseId, item.Quantity, cancellationToken);
            }

            await unitOfWork.CommitTransactionAsync(cancellationToken);
            return ToResponse(sale, customer.Name);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<SaleResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await FindAsync(id, cancellationToken);
        return ToResponse(sale, sale.Customer.Name);
    }

    public async Task<IReadOnlyList<SaleResponse>> ListAsync(Guid? warehouseId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var sales = await _sales.ListAsync(new SaleSearchSpecification(warehouseId, from, to), cancellationToken);
        return sales
            .OrderByDescending(sale => sale.Date)
            .Select(sale => ToResponse(sale, sale.Customer.Name))
            .ToList();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await FindAsync(id, cancellationToken);

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var item in sale.Items)
            {
                await stockService.AddStockAsync(item.ProductId, sale.WarehouseId, item.Quantity, cancellationToken);
            }

            _sales.Remove(sale);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private async Task<Sale> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _sales.FirstOrDefaultAsync(new SaleByIdSpecification(id), cancellationToken)
        ?? throw new NotFoundException("Sale was not found.");

    private static SaleResponse ToResponse(Sale sale, string customerName) => new()
    {
        Id = sale.Id,
        CustomerId = sale.CustomerId,
        CustomerName = customerName,
        WarehouseId = sale.WarehouseId,
        WarehouseName = sale.Warehouse?.Name ?? string.Empty,
        Date = sale.Date,
        TotalAmount = sale.TotalAmount,
        Items = sale.Items.Select(item => new SaleItemResponse
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.Product?.Name ?? string.Empty,
            ProductSku = item.Product?.Sku ?? string.Empty,
            Quantity = item.Quantity,
            SalePrice = item.SalePrice
        }).ToList()
    };
}
