namespace D365Sync.Api.Contracts;

public interface IProfileSnapshotProvider
{
    Task<IReadOnlyList<string>> GetFilteringAttributesAsync(string entityName, CancellationToken ct = default);
}
