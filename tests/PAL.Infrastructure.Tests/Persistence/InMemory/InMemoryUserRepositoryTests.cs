using FluentAssertions;
using PAL.Domain.Entities;
using PAL.Infrastructure.Persistence.InMemory;
using Xunit;

namespace PAL.Infrastructure.Tests.Persistence.InMemory;

public sealed class InMemoryUserRepositoryTests
{
    [Fact]
    public async Task CreateAndGetAllAsync_ShouldReturnUsersInDescendingOrder()
    {
        var repository = new InMemoryUserRepository();

        await repository.CreateAsync(new User
        {
            FirstName = "First",
            LastName = "User",
            Email = "first@example.com",
            CreatedAtUtc = DateTime.UtcNow
        });

        var secondId = await repository.CreateAsync(new User
        {
            FirstName = "Second",
            LastName = "User",
            Email = "second@example.com",
            CreatedAtUtc = DateTime.UtcNow
        });

        var users = await repository.GetAllAsync();

        users.Should().HaveCount(2);
        users[0].Id.Should().Be(secondId);
    }

    [Fact]
    public async Task EmailExistsAsync_ShouldRespectExcludingId()
    {
        var repository = new InMemoryUserRepository();

        var id = await repository.CreateAsync(new User
        {
            FirstName = "Alex",
            LastName = "Rivera",
            Email = "alex@example.com",
            CreatedAtUtc = DateTime.UtcNow
        });

        var existsForOther = await repository.EmailExistsAsync("alex@example.com", id + 1);
        var existsForSelf = await repository.EmailExistsAsync("alex@example.com", id);

        existsForOther.Should().BeTrue();
        existsForSelf.Should().BeFalse();
    }
}
