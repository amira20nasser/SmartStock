using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Reports;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public sealed class ReportsController(IReportService reportService) : ControllerBase
{
    [HttpGet("stock-levels")]
    public async Task<IActionResult> StockLevels(
        [FromQuery] Guid? warehouseId,
        [FromQuery] bool csv = false,
        CancellationToken cancellationToken = default)
    {
        var report = await reportService.GetStockLevelsReportAsync(warehouseId, cancellationToken);
        if (csv) return File(ToCsv(report), "text/csv", "stock-levels.csv");
        return Ok(new ApiSuccessResponse<IReadOnlyList<StockLevelReportItem>> { Data = report, Message = "Stock levels report generated." });
    }

    [HttpGet("sales-history")]
    public async Task<IActionResult> SalesHistory(
        [FromQuery] Guid? warehouseId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool csv = false,
        CancellationToken cancellationToken = default)
    {
        var report = await reportService.GetSalesHistoryReportAsync(warehouseId, from, to, cancellationToken);
        if (csv) return File(ToCsv(report), "text/csv", "sales-history.csv");
        return Ok(new ApiSuccessResponse<IReadOnlyList<SalesHistoryReportItem>> { Data = report, Message = "Sales history report generated." });
    }

    [HttpGet("purchase-history")]
    public async Task<IActionResult> PurchaseHistory(
        [FromQuery] Guid? warehouseId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool csv = false,
        CancellationToken cancellationToken = default)
    {
        var report = await reportService.GetPurchaseHistoryReportAsync(warehouseId, from, to, cancellationToken);
        if (csv) return File(ToCsv(report), "text/csv", "purchase-history.csv");
        return Ok(new ApiSuccessResponse<IReadOnlyList<PurchaseHistoryReportItem>> { Data = report, Message = "Purchase history report generated." });
    }

    private static byte[] ToCsv<T>(IReadOnlyList<T> items)
    {
        if (items.Count == 0) return Encoding.UTF8.GetBytes(string.Empty);

        var type = typeof(T);
        var properties = type.GetProperties();
        var sb = new StringBuilder();

        sb.AppendLine(string.Join(",", properties.Select(p => EscapeCsv(p.Name))));

        foreach (var item in items)
        {
            sb.AppendLine(string.Join(",", properties.Select(p =>
                EscapeCsv(p.GetValue(item)?.ToString() ?? string.Empty))));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
