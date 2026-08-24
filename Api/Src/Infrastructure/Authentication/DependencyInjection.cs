using System.Text;
using Application.Shared.Contracts.Authentication.Jwt;
using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Persistence.Otps;
using Domain.Users;
using Infrastructure.Authentication.Jwt;
using Infrastructure.Authentication.Otps;
using Infrastructure.Options;
using Infrastructure.Persistence.Contexts;
using Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication;

internal static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddAuthenticationServices(IConfiguration configuration)
            => services.AddJwtServices(configuration)
                .AddIdentityServices()
                .AddOtpServices(configuration);

        private IServiceCollection AddJwtServices(IConfiguration configuration)
        {
            var jwtSection = configuration.GetRequiredSection(JwtOptions.SectionName);

            var jwt = jwtSection.Get<JwtOptions>()
                      ?? throw new InvalidOperationException("Jwt section can't be bound.");

            services.Configure<JwtOptions>(jwtSection);
            
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwt.ValidIssuer,
                        ValidAudience = jwt.ValidAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
                    };
                });

            services.AddScoped<IJwtTokenService, JwtTokenService>();
            
            return services;
        
        }

        private IServiceCollection AddIdentityServices()
        {
            services.AddIdentityCore<User>()
                .AddEntityFrameworkStores<AppDbContext>();
            
            return services;
        }

        private IServiceCollection AddOtpServices(IConfiguration configuration)
        {
            services.AddSingleton<IOtpGenerator, OtpGenerator>();
            services.AddSingleton<IOtpHasher, OtpHasher>();
            services.AddScoped<IOtpRepository, OtpRepository>();
            

            services.Configure<OtpOptions>(
                configuration.GetSection(OtpOptions.SectionName));
            
            return services;
        }
    }
}