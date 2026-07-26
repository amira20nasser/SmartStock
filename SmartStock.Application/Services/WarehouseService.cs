using SmartStock.Application.Abstractions.Identity;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Warehouses;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Constants;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Enums;
using SmartStock.Domain.Exceptions;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class WarehouseService(IUnitOfWork unitOfWork, IIdentityService identityService) : IWarehouseService
{
    private readonly IGenericRepository<Warehouse, Guid> _warehouses = unitOfWork.GetRepository<Warehouse, Guid>();

    public async Task<WarehouseResponse> CreateAsync(CreateWarehouseRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateManagerAsync(request.ManagerId, cancellationToken);
        if (await _warehouses.ExistsAsync(warehouse => warehouse.ManagerId == request.ManagerId, cancellationToken))
            throw new ConflictException("This warehouse manager is already assigned to a warehouse.");

        var warehouse = new Warehouse { Id = Guid.NewGuid() };
        Apply(warehouse, request);
        await _warehouses.AddAsync(warehouse, cancellationToken);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(warehouse);
    }

    public async Task<WarehouseResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => ToResponse(await FindAsync(id, cancellationToken));

    public async Task<IReadOnlyList<WarehouseResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var warehouses = await _warehouses.ListAsync(new AllWarehousesSpecification(), cancellationToken);
        return warehouses.OrderBy(warehouse => warehouse.Name).Select(ToResponse).ToList();
    }

    public async Task<WarehouseResponse> UpdateAsync(Guid id, UpdateWarehouseRequest request, CancellationToken cancellationToken = default)
    {
        var warehouse = await FindAsync(id, cancellationToken);
        if (!string.Equals(warehouse.ManagerId, request.ManagerId, StringComparison.Ordinal))
        {
            await ValidateManagerAsync(request.ManagerId, cancellationToken);
            if (await _warehouses.ExistsAsync(candidate => candidate.ManagerId == request.ManagerId, cancellationToken))
                throw new ConflictException("This warehouse manager is already assigned to a warehouse.");
        }

        Apply(warehouse, request);
        _warehouses.Update(warehouse);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(warehouse);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _warehouses.Remove(await FindAsync(id, cancellationToken));
        await unitOfWork.SaveChangesAsync();
    }

    private async Task ValidateManagerAsync(string managerId, CancellationToken cancellationToken)
    {
        var manager = await identityService.FindByIdAsync(managerId) ?? throw new NotFoundException("Warehouse manager was not found.");
        if (manager.AccountStatus != AccountStatus.Active || !await identityService.IsInRoleAsync(manager, Roles.WarehouseManager))
            throw new ValidationException("The assigned user must be an active WarehouseManager.");
    }

    private async Task<Warehouse> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _warehouses.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Warehouse was not found.");

    private static void Apply(Warehouse warehouse, CreateWarehouseRequest request)
    {
        warehouse.Name = request.Name.Trim();
        warehouse.Location = request.Location.Trim();
        warehouse.ManagerId = request.ManagerId;
    }

    private static WarehouseResponse ToResponse(Warehouse warehouse) => new()
    {
        Id = warehouse.Id, Name = warehouse.Name, Location = warehouse.Location, ManagerId = warehouse.ManagerId
    };
}
