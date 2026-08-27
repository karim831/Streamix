using Infrastructure.Authentication;
using Infrastructure.Emails;
using Infrastructure.Messaging;
using Infrastructure.Options;
using Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;


namespace Infrastructure;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddInfrastructureServices(IConfiguration configuration)
            => services
                .AddPersistenceServices(configuration)
                .AddAuthenticationServices(configuration)
                .AddEmailServices(configuration)
                .AddMessagingServices(configuration)
                .AddHealthCheckServices(configuration);

        private IServiceCollection AddHealthCheckServices(IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddNpgSql(configuration.GetConnectionString(ConnectionStrings.Database)
                           ?? throw new InvalidOperationException(
                               $"Connection string '{ConnectionStrings.Database}' not found."))
                .AddRedis(configuration.GetConnectionString(ConnectionStrings.Redis)
                          ?? throw new InvalidOperationException(
                              $"Connection string '{ConnectionStrings.Redis}' not found."));

            return services;
        }
        
    }
}