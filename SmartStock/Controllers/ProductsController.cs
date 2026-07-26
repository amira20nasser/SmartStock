using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Products;
using SmartStock.Domain.Constants;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] string? category, CancellationToken cancellationToken)
    {
        var products = await productService.ListAsync(search, category, cancellationToken);
        return Ok(new ApiSuccessResponse<IReadOnlyList<ProductResponse>> { Data = products, Message = "Products retrieved successfully." });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(id, cancellationToken);
        return Ok(new ApiSuccessResponse<ProductResponse> { Data = product, Message = "Product retrieved successfully." });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await productService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { product.Id }, new ApiSuccessResponse<ProductResponse> { Data = product, Message = "Product created successfully." });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await productService.UpdateAsync(id, request, cancellationToken);
        return Ok(new ApiSuccessResponse<ProductResponse> { Data = product, Message = "Product updated successfully." });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.WarehouseManager)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await productService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
