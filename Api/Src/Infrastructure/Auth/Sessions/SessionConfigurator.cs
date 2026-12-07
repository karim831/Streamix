using Application.Shared.Contracts.Authentication.Sessions;
using Application.Shared.Contracts.Configurators;
using Infrastructure.Auth.Sessions.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.Auth.Sessions;

internal sealed class SessionConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SessionOptions>()
            .BindConfiguration(SessionOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<SessionOptions>, SessionOptionsValidator>();

        services.AddScoped<ISessionManager, SessionManager>();
    }
}