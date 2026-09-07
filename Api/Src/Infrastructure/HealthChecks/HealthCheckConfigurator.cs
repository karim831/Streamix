using Application.Shared.Contracts.Configurators;
using Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.HealthChecks;

internal sealed class HealthCheckConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddNpgSql(configuration.GetConnectionString(ConnectionStrings.Database)
                       ?? throw new InvalidOperationException(
                           $"Connection string '{ConnectionStrings.Database}' not found."))
            .AddRedis(configuration.GetConnectionString(ConnectionStrings.Redis)
                      ?? throw new InvalidOperationException(
                          $"Connection string '{ConnectionStrings.Redis}' not found."));
    }
}