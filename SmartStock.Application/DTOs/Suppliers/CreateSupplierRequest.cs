using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Suppliers;

public class CreateSupplierRequest
{
    [Required, StringLength(150)] public string Name { get; init; } = string.Empty;
    [StringLength(30)] public string? Phone { get; init; }
    [StringLength(100)] public string? Email { get; init; }
}
