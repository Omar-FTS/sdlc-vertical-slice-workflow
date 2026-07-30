using D365Sync.Api.Infrastructure.Telemetry;

namespace D365Sync.Api.Setup;

public static class AddTelemetryExtensions
{
    public static IServiceCollection AddTelemetry(this IServiceCollection services)
    {
        services.AddSingleton<ITelemetryEmitter, TelemetryEmitter>();
        return services;
    }
}
