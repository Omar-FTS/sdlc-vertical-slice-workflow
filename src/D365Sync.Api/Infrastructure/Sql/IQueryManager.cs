namespace D365Sync.Api.Infrastructure.Sql;

public interface IQueryManager<T> where T : IBaseModel
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<Guid> InsertAsync(T model, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
