using PAL.Application.Abstractions;

namespace PAL.Application.Features.Dashboard;

public sealed class DashboardService(IDashboardReadRepository dashboardReadRepository) : IDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var userCount = await dashboardReadRepository.GetUserCountAsync(cancellationToken);

        return new DashboardSummaryDto
        {
            TotalUsers = userCount,
            GeneratedAtUtc = DateTime.UtcNow
        };
    }
}
