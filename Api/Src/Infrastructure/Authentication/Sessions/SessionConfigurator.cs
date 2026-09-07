using Application.Shared.Contracts.Authentication.Sessions;
using Application.Shared.Contracts.Configurators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Authentication.Sessions;

internal sealed class SessionConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SessionOptions>()
            .BindConfiguration(SessionOptions.SectionName);
            
        services.AddSingleton<ISessionTokenGenerator, SessionTokenGenerator>();

    }
}