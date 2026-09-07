using System.Text;
using Application.Shared.Contracts.Configurators;
using Infrastructure.Authentication.Jwts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Presentation.Configurations.Jwts;

internal sealed class JwtConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetRequiredSection(JwtOptions.SectionName);
        var jwt = jwtSection.Get<JwtOptions>()
                  ?? throw new InvalidOperationException("Jwt section can't be bound.");

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = BuildValidationParameters(jwt, validateLifetime: true);
            })
            .AddJwtBearer(JwtSchemes.RefreshScheme, options =>
            {
                options.TokenValidationParameters = BuildValidationParameters(jwt, validateLifetime: false);
            });
    }
    
    private static TokenValidationParameters
        BuildValidationParameters(JwtOptions jwt, bool validateLifetime) => new()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = validateLifetime,
        ValidIssuer = jwt.ValidIssuer,
        ValidAudience = jwt.ValidAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
    };

}