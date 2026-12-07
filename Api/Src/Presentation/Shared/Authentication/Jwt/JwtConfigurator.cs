using System.Text;
using Application.Shared.Contracts.Configurators;
using Infrastructure.Auth.Jwts.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Shared.Authentication.Jwt;

internal sealed class JwtConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtSchemes.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtSchemes.AuthenticationScheme;
            })
            .AddJwtBearer(JwtSchemes.AuthenticationScheme)
            .AddJwtBearer(JwtSchemes.RefreshScheme);
        
        
        ConfigureAuthenticationScheme(services, configuration);
        ConfigureRefreshScheme(services, configuration);
    }

    private static void ConfigureAuthenticationScheme(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtBearerOptions>(JwtSchemes.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((ops, jwtAccessor) =>
            {
                var jwt = jwtAccessor.Value;
                ops.TokenValidationParameters = BuildValidationParameters(jwt, validateLifetime: true);

                ops.Events = new JwtBearerEvents()
                {
                    OnChallenge = OnChallenge,
                    OnForbidden = OnForbidden
                };
            });
    }
    
    private static void ConfigureRefreshScheme(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtBearerOptions>(JwtSchemes.RefreshScheme)
            .Configure<IOptions<JwtOptions>>((ops, jwtAccessor) =>
            {
                var jwt = jwtAccessor.Value;
                ops.TokenValidationParameters = BuildValidationParameters(jwt, validateLifetime: false);

                ops.Events = new JwtBearerEvents()
                {
                    OnChallenge = OnChallenge,
                    OnForbidden = OnForbidden
                };
            });
    }

    private static TokenValidationParameters BuildValidationParameters(
        JwtOptions jwt,
        bool validateLifetime) =>
        new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = validateLifetime,
            ValidIssuer = jwt.ValidIssuer,
            ValidAudience = jwt.ValidAudience,
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
        };

    private static Task WriteErrorAsync(
        HttpContext context,
        int status,
        string title,
        string detail) =>
        ApiErrorResultWriter.WriteAsync(context, status, title, detail);
    
    
    private static Func<JwtBearerChallengeContext, Task> OnChallenge => 
        context => 
        {
            context.HandleResponse();
            
            return WriteErrorAsync(
                context.HttpContext,
                StatusCodes.Status401Unauthorized,
                "AUTHENTICATION_REQUIRED",
                "Authentication is required."); 
        };


    private static Func<ForbiddenContext, Task> OnForbidden =>
        context => 
            WriteErrorAsync(
                context.HttpContext,
                StatusCodes.Status403Forbidden,
                "FORBIDDEN",
                "You do not have permission to access this resource.");
}