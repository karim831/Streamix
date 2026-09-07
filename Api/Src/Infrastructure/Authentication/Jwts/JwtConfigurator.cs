using System.Text;
using Application.Shared.Contracts.Authentication.Jwt;
using Application.Shared.Contracts.Configurators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication.Jwts;

internal sealed class JwtConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName);
         
            
        services.AddSingleton(sp =>
        {
            var jwt = sp.GetRequiredService<IOptions<JwtOptions>>().Value;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            return new SigningCredentials(key, jwt.Algorithm);
        });

        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
    }
}