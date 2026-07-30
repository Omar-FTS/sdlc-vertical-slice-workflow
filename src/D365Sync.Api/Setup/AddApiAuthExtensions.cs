using D365Sync.Api.Infrastructure.Identity;

namespace D365Sync.Api.Setup;

public static class AddApiAuthExtensions
{
    public static IServiceCollection AddApiAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserAccessor, CurrentUserAccessor>();
        services.AddAuthorization();

        // Microsoft.Identity.Web bearer-token wiring lands with the first authenticated endpoint (T-0xx);
        // scaffolded here so Setup/ owns the composition per the vertical-slice convention.
        return services;
    }
}
