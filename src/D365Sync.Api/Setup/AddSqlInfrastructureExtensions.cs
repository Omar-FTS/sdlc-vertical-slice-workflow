using D365Sync.Api.Infrastructure.Sql;

namespace D365Sync.Api.Setup;

public static class AddSqlInfrastructureExtensions
{
    public static IServiceCollection AddSqlInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ISqlConnectionFactory, ConnectionFactory>();
        services.AddTransient(typeof(IQueryManager<>), typeof(QueryManager<>));
        return services;
    }
}
