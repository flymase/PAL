using PAL.Application.Abstractions;

namespace PAL.Infrastructure.Persistence.Dapper;

public sealed class NoOpDashboardReadRepository : IDashboardReadRepository
{
    public Task<int> GetUserCountAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(0);
    }
}
