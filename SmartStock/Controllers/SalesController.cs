using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Sales;
using SmartStock.Domain.Constants;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize]
public sealed class SalesController(ISaleService saleService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? warehouseId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var sales = await saleService.ListAsync(warehouseId, from, to, cancellationToken);
        return Ok(new ApiSuccessResponse<IReadOnlyList<SaleResponse>> { Data = sales, Message = "Sales retrieved successfully." });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var sale = await saleService.GetByIdAsync(id, cancellationToken);
        return Ok(new ApiSuccessResponse<SaleResponse> { Data = sale, Message = "Sale retrieved successfully." });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager + "," + Roles.WarehouseStaff)]
    public async Task<IActionResult> Create([FromBody] CreateSaleRequest request, CancellationToken cancellationToken)
    {
        var sale = await saleService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { sale.Id }, new ApiSuccessResponse<SaleResponse> { Data = sale, Message = "Sale recorded successfully." });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await saleService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
