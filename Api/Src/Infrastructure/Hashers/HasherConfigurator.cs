using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Authentication.Sessions;
using Application.Shared.Contracts.Configurators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Hashers;

internal sealed class HasherConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<HasherOptions>(
            configuration.GetSection(HasherOptions.SectionName));

            
        services.AddSingleton<HmacSha256Hasher>();
        services.AddSingleton<IOtpHasher>(sp => sp.GetRequiredService<HmacSha256Hasher>());
        services.AddSingleton<ISessionTokenHasher>(sp => sp.GetRequiredService<HmacSha256Hasher>());

    }
}