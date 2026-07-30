namespace D365Sync.Api.Infrastructure.Telemetry;

public static class TelemetryCatalog
{
    public static class Events
    {
        public const string DeviceEnrolled = "device.enrolled";
    }

    public static class Metrics
    {
        public const string ChangeFeedDepth = "change_feed.depth";
    }
}
