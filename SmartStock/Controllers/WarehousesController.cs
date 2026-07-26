using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Warehouses;
using SmartStock.Domain.Constants;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/warehouses")]
[Authorize]
public sealed class WarehousesController(IWarehouseService warehouseService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) => Ok(new ApiSuccessResponse<IReadOnlyList<WarehouseResponse>> { Data = await warehouseService.ListAsync(cancellationToken), Message = "Warehouses retrieved successfully." });

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken) => Ok(new ApiSuccessResponse<WarehouseResponse> { Data = await warehouseService.GetByIdAsync(id, cancellationToken), Message = "Warehouse retrieved successfully." });

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(CreateWarehouseRequest request, CancellationToken cancellationToken)
    {
        var warehouse = await warehouseService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { warehouse.Id }, new ApiSuccessResponse<WarehouseResponse> { Data = warehouse, Message = "Warehouse created successfully." });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(Guid id, UpdateWarehouseRequest request, CancellationToken cancellationToken) => Ok(new ApiSuccessResponse<WarehouseResponse> { Data = await warehouseService.UpdateAsync(id, request, cancellationToken), Message = "Warehouse updated successfully." });

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await warehouseService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
