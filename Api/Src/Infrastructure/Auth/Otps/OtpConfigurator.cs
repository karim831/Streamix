using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Configurators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Auth.Otps;

internal sealed class OtpConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IOtpManager, OtpManager>();

        services.AddOptions<OtpOptions>()
            .BindConfiguration(OtpOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}