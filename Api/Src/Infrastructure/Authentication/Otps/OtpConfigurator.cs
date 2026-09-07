using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Configurators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Authentication.Otps;

internal sealed class OtpConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IOtpGenerator, OtpGenerator>();
            
        services.Configure<OtpOptions>(
            configuration.GetSection(OtpOptions.SectionName));

    }
}