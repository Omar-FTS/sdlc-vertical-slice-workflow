using System.Data;

namespace D365Sync.Api.Infrastructure.Sql;

public interface ISqlConnectionFactory
{
    Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken ct = default);
}
