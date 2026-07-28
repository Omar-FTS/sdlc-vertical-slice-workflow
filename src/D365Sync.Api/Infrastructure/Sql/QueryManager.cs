using Dapper;

namespace D365Sync.Api.Infrastructure.Sql;

/// <summary>Trivial CRUD only — anything touching sync.* transactional/locking semantics goes through a dedicated SyncStore repository.</summary>
public sealed class QueryManager<T> : IQueryManager<T> where T : IBaseModel
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private static readonly string TableName = T.GetTableName();
    private static readonly string InsertColumns = string.Join(", ", InsertProperties.Select(p => p.Name));
    private static readonly string InsertParameters = string.Join(", ", InsertProperties.Select(p => "@" + p.Name));

    private static IEnumerable<System.Reflection.PropertyInfo> InsertProperties =>
        typeof(T).GetProperties().Where(p => p.CanRead && p.CanWrite && p.Name != "Id");

    public QueryManager(ISqlConnectionFactory connectionFactory)
        => _connectionFactory = connectionFactory;

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<T>(
            $"SELECT * FROM {TableName} WHERE Id = @Id", new { Id = id });
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        var rows = await connection.QueryAsync<T>($"SELECT * FROM {TableName}");
        return rows.AsList();
    }

    public async Task<Guid> InsertAsync(T model, CancellationToken ct = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        return await connection.ExecuteScalarAsync<Guid>(
            $"INSERT INTO {TableName} ({InsertColumns}) OUTPUT INSERTED.Id VALUES ({InsertParameters})", model);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        await connection.ExecuteAsync($"DELETE FROM {TableName} WHERE Id = @Id", new { Id = id });
    }
}
