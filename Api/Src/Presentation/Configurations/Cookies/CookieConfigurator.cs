using Application.Shared.Contracts.Configurators;

namespace Presentation.Configurations.Cookies;

internal sealed class CookieConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SessionTokenCookieOptions>()
            .BindConfiguration(SessionTokenCookieOptions.SectionName);
    }
}