using System.ComponentModel.DataAnnotations;

namespace SmartStock.Application.DTOs.Stock;

public class SetLowStockThresholdRequest
{
    [Range(0, int.MaxValue)] public int LowStockThreshold { get; init; }
}
