using System.Data;
using Microsoft.Data.SqlClient;

namespace PAL.Infrastructure.Persistence.Dapper;

public sealed class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    public IDbConnection CreateConnection() => new SqlConnection(connectionString);
}
