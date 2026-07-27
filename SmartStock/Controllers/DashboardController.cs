using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Dashboard;

namespace SmartStock.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public sealed class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var dashboard = await dashboardService.GetDashboardAsync(cancellationToken);
        return Ok(new ApiSuccessResponse<DashboardResponse> { Data = dashboard, Message = "Dashboard retrieved successfully." });
    }
}
