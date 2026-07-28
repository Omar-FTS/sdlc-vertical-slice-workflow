using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace D365Sync.Api.Infrastructure.Sql;

public sealed class ConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString;

    public ConnectionFactory(IConfiguration configuration)
        => _connectionString = configuration.GetConnectionString("SyncDb")
            ?? throw new InvalidOperationException("Connection string 'SyncDb' is not configured.");

    public async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken ct = default)
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        return connection;
    }
}
