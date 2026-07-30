namespace D365Sync.Api.Setup;

public static class AddWorkersExtensions
{
    /// <summary>Registers thin worker hosts + their slice delegates. Empty until the first worker lands (T-059+); gated by Workers:Enabled so a staging slot can run the API without workers.</summary>
    public static IServiceCollection AddWorkers(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }
}
