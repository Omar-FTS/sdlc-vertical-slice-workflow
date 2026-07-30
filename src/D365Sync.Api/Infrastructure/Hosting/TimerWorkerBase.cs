using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace D365Sync.Api.Infrastructure.Hosting;

public abstract class TimerWorkerBase : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    protected TimerWorkerBase(IServiceScopeFactory scopeFactory)
        => _scopeFactory = scopeFactory;

    protected abstract string WorkerName { get; }
    protected abstract TimeSpan Interval { get; }

    protected abstract Task TickAsync(IServiceScope scope, CancellationToken ct);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            using var scope = _scopeFactory.CreateScope();
            await TickAsync(scope, stoppingToken);
        }
    }
}
