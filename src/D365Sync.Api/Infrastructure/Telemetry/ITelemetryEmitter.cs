namespace D365Sync.Api.Infrastructure.Telemetry;

public interface ITelemetryEmitter
{
    void TrackEvent(string name, IReadOnlyDictionary<string, string>? properties = null);
    void TrackMetric(string name, double value);
}
