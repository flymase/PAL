using FluentAssertions;
using PAL.Application.Abstractions;
using PAL.Application.Features.Users;
using PAL.Domain.Entities;
using Xunit;

namespace PAL.Application.Tests.Features.Users;

public sealed class UserServiceTests
{
    [Fact]
    public async Task CreateUserAsync_ShouldCreateUser_WhenRequestIsValid()
    {
        var repository = new FakeUserRepository();
        var service = new UserService(repository);

        var id = await service.CreateUserAsync(new CreateUserRequest
        {
            FirstName = "Alex",
            LastName = "Rivera",
            Email = "alex@example.com"
        });

        id.Should().BeGreaterThan(0);

        var users = await service.GetUsersAsync();
        users.Should().ContainSingle();
        users[0].Email.Should().Be("alex@example.com");
    }

    [Fact]
    public async Task CreateUserAsync_ShouldThrow_WhenEmailAlreadyExists()
    {
        var repository = new FakeUserRepository();
        var service = new UserService(repository);

        await service.CreateUserAsync(new CreateUserRequest
        {
            FirstName = "Alex",
            LastName = "Rivera",
            Email = "alex@example.com"
        });

        var action = () => service.CreateUserAsync(new CreateUserRequest
        {
            FirstName = "Maria",
            LastName = "Stone",
            Email = "alex@example.com"
        });

        await action.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task UpdateUserAsync_ShouldReturnFalse_WhenUserDoesNotExist()
    {
        var repository = new FakeUserRepository();
        var service = new UserService(repository);

        var updated = await service.UpdateUserAsync(new UpdateUserRequest
        {
            Id = 42,
            FirstName = "Missing",
            LastName = "User",
            Email = "missing@example.com"
        });

        updated.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteUserAsync_ShouldDeleteUser_WhenUserExists()
    {
        var repository = new FakeUserRepository();
        var service = new UserService(repository);

        var id = await service.CreateUserAsync(new CreateUserRequest
        {
            FirstName = "Alex",
            LastName = "Rivera",
            Email = "alex@example.com"
        });

        var deleted = await service.DeleteUserAsync(id);

        deleted.Should().BeTrue();
        (await service.GetUsersAsync()).Should().BeEmpty();
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        private readonly List<User> users = [];
        private int nextId = 1;

        public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<User>>(users.OrderByDescending(u => u.Id).ToList());
        }

        public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(users.SingleOrDefault(u => u.Id == id));
        }

        public Task<int> CreateAsync(User user, CancellationToken cancellationToken = default)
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

        public Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default)
        {
            var index = users.FindIndex(existing => existing.Id == user.Id);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            users[index] = user;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var removed = users.RemoveAll(user => user.Id == id);
            return Task.FromResult(removed > 0);
        }

        public Task<bool> EmailExistsAsync(string email, int? excludingUserId = null, CancellationToken cancellationToken = default)
        {
            var exists = users.Any(user =>
                user.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                && (!excludingUserId.HasValue || user.Id != excludingUserId.Value));

            return Task.FromResult(exists);
        }
    }
}
