using PAL.Application.Abstractions;

namespace PAL.Infrastructure.Persistence.InMemory;

public sealed class InMemoryDashboardReadRepository(IUserRepository userRepository) : IDashboardReadRepository
{
    public async Task<int> GetUserCountAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return users.Count;
    }
}
