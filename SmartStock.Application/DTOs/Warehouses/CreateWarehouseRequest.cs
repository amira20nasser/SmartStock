using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Warehouses;

public class CreateWarehouseRequest
{
    [Required, StringLength(150)] public string Name { get; init; } = string.Empty;
    [Required, StringLength(250)] public string Location { get; init; } = string.Empty;
    [Required] public string ManagerId { get; init; } = string.Empty;
}
