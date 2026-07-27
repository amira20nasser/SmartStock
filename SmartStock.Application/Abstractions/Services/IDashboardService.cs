using SmartStock.Application.DTOs.Dashboard;

namespace SmartStock.Application.Abstractions.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default);
}
