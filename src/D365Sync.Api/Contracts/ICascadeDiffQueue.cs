namespace D365Sync.Api.Contracts;

public interface ICascadeDiffQueue
{
    Task EnqueueAsync(Guid recordId, CancellationToken ct = default);
}
