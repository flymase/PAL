using Dapper;
using PAL.Application.Abstractions;
using PAL.Domain.Entities;

namespace PAL.Infrastructure.Persistence.Dapper;

public sealed class UserRepository(ISqlConnectionFactory sqlConnectionFactory) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, FirstName, LastName, Email, CreatedAtUtc
            FROM dbo.Users
            ORDER BY Id DESC;
            """;

        using var connection = sqlConnectionFactory.CreateConnection();
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var users = await connection.QueryAsync<User>(command);
        return users.ToList();
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, FirstName, LastName, Email, CreatedAtUtc
            FROM dbo.Users
            WHERE Id = @Id;
            """;

        using var connection = sqlConnectionFactory.CreateConnection();
        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<User>(command);
    }

    public async Task<int> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.Users (FirstName, LastName, Email, CreatedAtUtc)
            VALUES (@FirstName, @LastName, @Email, @CreatedAtUtc);

            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new
            {
                user.FirstName,
                user.LastName,
                user.Email,
                user.CreatedAtUtc
            },
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }

    public async Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Users
            SET FirstName = @FirstName,
                LastName = @LastName,
                Email = @Email
            WHERE Id = @Id;
            """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email
            },
            cancellationToken: cancellationToken);

        var affectedRows = await connection.ExecuteAsync(command);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbo.Users WHERE Id = @Id;";

        using var connection = sqlConnectionFactory.CreateConnection();
        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        var affectedRows = await connection.ExecuteAsync(command);
        return affectedRows > 0;
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludingUserId = null, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Users
            WHERE LOWER(Email) = LOWER(@Email)
              AND (@ExcludingUserId IS NULL OR Id <> @ExcludingUserId);
            """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new
            {
                Email = email,
                ExcludingUserId = excludingUserId
            },
            cancellationToken: cancellationToken);

        var count = await connection.ExecuteScalarAsync<int>(command);
        return count > 0;
    }
}
