using Infrastructure.Authentication;
using Infrastructure.Emails;
using Infrastructure.Messaging;
using Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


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
                .AddMessagingServices(configuration);
    }
}