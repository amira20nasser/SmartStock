using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Sales;

public class CreateSaleItemRequest
{
    [Required] public Guid ProductId { get; init; }
    [Range(1, int.MaxValue)] public int Quantity { get; init; }
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal SalePrice { get; init; }
}
