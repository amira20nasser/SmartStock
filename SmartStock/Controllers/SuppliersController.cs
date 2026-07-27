using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Suppliers;
using SmartStock.Domain.Constants;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/suppliers")]
[Authorize]
public sealed class SuppliersController(ISupplierService supplierService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var suppliers = await supplierService.ListAsync(search, cancellationToken);
        return Ok(new ApiSuccessResponse<IReadOnlyList<SupplierResponse>> { Data = suppliers, Message = "Suppliers retrieved successfully." });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var supplier = await supplierService.GetByIdAsync(id, cancellationToken);
        return Ok(new ApiSuccessResponse<SupplierResponse> { Data = supplier, Message = "Supplier retrieved successfully." });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Create([FromBody] CreateSupplierRequest request, CancellationToken cancellationToken)
    {
        var supplier = await supplierService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { supplier.Id }, new ApiSuccessResponse<SupplierResponse> { Data = supplier, Message = "Supplier created successfully." });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSupplierRequest request, CancellationToken cancellationToken)
    {
        var supplier = await supplierService.UpdateAsync(id, request, cancellationToken);
        return Ok(new ApiSuccessResponse<SupplierResponse> { Data = supplier, Message = "Supplier updated successfully." });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await supplierService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
