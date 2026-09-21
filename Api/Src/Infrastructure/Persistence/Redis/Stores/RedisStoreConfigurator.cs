using Application.Shared.Contracts.Configurators;
using Infrastructure.Persistence.Redis.Stores.Otps;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.Redis.Stores;

internal sealed class RedisStoreConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<OtpStore>();
    }
}