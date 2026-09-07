using Application.Shared.Contracts.Configurators;
using Application.Shared.Contracts.Persistence.Otps;
using Application.Shared.Contracts.Persistence.Sessions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.Stores;

internal sealed class StoreConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IOtpStore, OtpStore>();
        services.AddScoped<ISessionStore, SessionStore>();
    }
}