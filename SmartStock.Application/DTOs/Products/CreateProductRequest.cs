using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Products;

public class CreateProductRequest
{
    [Required, StringLength(150)] public string Name { get; init; } = string.Empty;
    [Required, StringLength(64)] public string Sku { get; init; } = string.Empty;
    [StringLength(100)] public string? Category { get; init; }
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal UnitPrice { get; init; }
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal CostPrice { get; init; }
    [Required, StringLength(30)] public string UnitOfMeasure { get; init; } = string.Empty;
}
