using System.Diagnostics.Metrics;
using System.Diagnostics;

namespace D365Sync.Api.Infrastructure.Telemetry;

/// <summary>The single chokepoint for TrackEvent/TrackMetric calls — enforced by ArchitectureTests rule (f).</summary>
public sealed class TelemetryEmitter : ITelemetryEmitter
{
    private static readonly ActivitySource ActivitySource = new("D365Sync");
    private static readonly Meter Meter = new("D365Sync");

    public void TrackEvent(string name, IReadOnlyDictionary<string, string>? properties = null)
    {
        using var activity = ActivitySource.StartActivity(name);
        if (properties is null || activity is null)
        {
            return;
        }

        foreach (var (key, value) in properties)
        {
            activity.SetTag(key, value);
        }
    }

    public void TrackMetric(string name, double value)
        => Meter.CreateCounter<double>(name).Add(value);
}
