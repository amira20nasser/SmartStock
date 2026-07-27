using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Purchases;

public class CreatePurchaseRequest
{
    [Required] public Guid SupplierId { get; init; }
    [Required] public Guid WarehouseId { get; init; }
    public DateTime Date { get; init; } = DateTime.UtcNow;
    [Required, MinLength(1)] public IReadOnlyList<CreatePurchaseItemRequest> Items { get; init; } = [];
}
