using Application.Shared.Contracts.Configurators;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Presentation.Shared.Cookies.Sessions;

internal sealed class SessionCookieConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddCookieOptions<SessionTokenCookieOptions>(SessionTokenCookieOptions.SectionName);
        
        services.TryAddScoped<SessionCookieManager>();
    }
}
