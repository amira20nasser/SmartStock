using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Purchases;
using SmartStock.Domain.Constants;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/purchases")]
[Authorize]
public sealed class PurchasesController(IPurchaseService purchaseService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid? warehouseId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var purchases = await purchaseService.ListAsync(warehouseId, from, to, cancellationToken);
        return Ok(new ApiSuccessResponse<IReadOnlyList<PurchaseResponse>> { Data = purchases, Message = "Purchases retrieved successfully." });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var purchase = await purchaseService.GetByIdAsync(id, cancellationToken);
        return Ok(new ApiSuccessResponse<PurchaseResponse> { Data = purchase, Message = "Purchase retrieved successfully." });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager + "," + Roles.WarehouseStaff)]
    public async Task<IActionResult> Create([FromBody] CreatePurchaseRequest request, CancellationToken cancellationToken)
    {
        var purchase = await purchaseService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { purchase.Id }, new ApiSuccessResponse<PurchaseResponse> { Data = purchase, Message = "Purchase recorded successfully." });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await purchaseService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
