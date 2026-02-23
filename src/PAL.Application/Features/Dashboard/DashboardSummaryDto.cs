namespace PAL.Application.Features.Dashboard;

public sealed class DashboardSummaryDto
{
    public int TotalUsers { get; init; }
    public DateTime GeneratedAtUtc { get; init; }
}
