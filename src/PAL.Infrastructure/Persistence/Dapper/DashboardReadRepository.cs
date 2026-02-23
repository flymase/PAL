using Dapper;
using PAL.Application.Abstractions;

namespace PAL.Infrastructure.Persistence.Dapper;

public sealed class DashboardReadRepository(ISqlConnectionFactory sqlConnectionFactory) : IDashboardReadRepository
{
    public async Task<int> GetUserCountAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.Users;";

        using var connection = sqlConnectionFactory.CreateConnection();
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        return await connection.ExecuteScalarAsync<int>(command);
    }
}
