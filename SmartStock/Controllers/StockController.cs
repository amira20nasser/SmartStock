using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Stock;
using SmartStock.Domain.Constants;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/stock")]
[Authorize]
public sealed class StockController(IStockService stockService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListByWarehouse(CancellationToken cancellationToken)
    {
        var stock = await stockService.ListByWarehouseAsync(cancellationToken);
        return Ok(new ApiSuccessResponse<IReadOnlyList<WarehouseStockResponse>> { Data = stock, Message = "Stock retrieved successfully." });
    }

    [HttpGet("warehouse/{warehouseId:guid}")]
    public async Task<IActionResult> GetByWarehouse(Guid warehouseId, CancellationToken cancellationToken)
    {
        var stock = await stockService.GetByWarehouseAsync(warehouseId, cancellationToken);
        return Ok(new ApiSuccessResponse<IReadOnlyList<StockResponse>> { Data = stock, Message = "Warehouse stock retrieved successfully." });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var stock = await stockService.GetByIdAsync(id, cancellationToken);
        return Ok(new ApiSuccessResponse<StockResponse> { Data = stock, Message = "Stock record retrieved successfully." });
    }

    [HttpPut("{id:guid}/threshold")]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> SetLowStockThreshold(Guid id, [FromBody] SetLowStockThresholdRequest request, CancellationToken cancellationToken)
    {
        var stock = await stockService.SetLowStockThresholdAsync(id, request, cancellationToken);
        return Ok(new ApiSuccessResponse<StockResponse> { Data = stock, Message = "Low stock threshold updated successfully." });
    }
}
