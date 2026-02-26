using PAL.Application.Abstractions;
using PAL.Domain.Entities;

namespace PAL.Infrastructure.Persistence.InMemory;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> users = [];
    private int nextId = 1;
    private readonly object sync = new();

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (sync)
        {
            return Task.FromResult<IReadOnlyList<User>>(users.OrderByDescending(u => u.Id).ToList());
        }
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (sync)
        {
            return Task.FromResult(users.SingleOrDefault(u => u.Id == id));
        }
    }

    public Task<int> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        lock (sync)
        {
            var created = new User
            {
                Id = nextId++,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CreatedAtUtc = user.CreatedAtUtc
            };

            users.Add(created);
            return Task.FromResult(created.Id);
        }
    }

    public Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        lock (sync)
        {
            var index = users.FindIndex(existing => existing.Id == user.Id);

            if (index < 0)
            {
                return Task.FromResult(false);
            }

            users[index] = user;
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (sync)
        {
            var removed = users.RemoveAll(user => user.Id == id);
            return Task.FromResult(removed > 0);
        }
    }

    public Task<bool> EmailExistsAsync(string email, int? excludingUserId = null, CancellationToken cancellationToken = default)
    {
        lock (sync)
        {
            var exists = users.Any(user =>
                user.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                && (!excludingUserId.HasValue || user.Id != excludingUserId.Value));

            return Task.FromResult(exists);
        }
    }
}
