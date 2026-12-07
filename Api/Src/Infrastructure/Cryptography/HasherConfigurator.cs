using Application.Shared.Contracts.Configurators;
using Infrastructure.Cryptography.Sha256;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Cryptography;

internal sealed class HasherConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHasher<HmacSha256Hasher, HmacSha256HasherOptions>(HmacSha256HasherOptions.SectionName);
    }
}