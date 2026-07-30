using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace D365Sync.Api.Infrastructure.Hosting;

public abstract class QueueWorkerBase : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    protected QueueWorkerBase(IServiceScopeFactory scopeFactory)
        => _scopeFactory = scopeFactory;

    protected abstract string WorkerName { get; }

    protected abstract Task ProcessMessageAsync(IServiceScope scope, CancellationToken ct);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            await ProcessMessageAsync(scope, stoppingToken);
        }
    }
}
