namespace PAL.Application.Abstractions;

public interface IDashboardReadRepository
{
    Task<int> GetUserCountAsync(CancellationToken cancellationToken = default);
}
