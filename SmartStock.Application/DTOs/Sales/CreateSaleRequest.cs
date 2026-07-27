using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Sales;

public class CreateSaleRequest
{
    [Required] public Guid CustomerId { get; init; }
    [Required] public Guid WarehouseId { get; init; }
    public DateTime Date { get; init; } = DateTime.UtcNow;
    [Required, MinLength(1)] public IReadOnlyList<CreateSaleItemRequest> Items { get; init; } = [];
}
