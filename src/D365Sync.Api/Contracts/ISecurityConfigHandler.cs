namespace D365Sync.Api.Contracts;

public interface ISecurityConfigHandler
{
    Task HandleAsync(string messageName, CancellationToken ct = default);
}
