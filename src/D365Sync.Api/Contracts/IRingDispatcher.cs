namespace D365Sync.Api.Contracts;

public interface IRingDispatcher
{
    Task DispatchAsync(Guid deviceId, CancellationToken ct = default);
}
