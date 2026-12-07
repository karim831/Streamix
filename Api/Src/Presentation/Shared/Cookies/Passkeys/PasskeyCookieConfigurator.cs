using Application.Shared.Contracts.Configurators;
using Infrastructure.Cors;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Presentation.Shared.Cookies.Sessions;

namespace Presentation.Shared.Cookies.Passkeys;

internal sealed class PasskeyCookieConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {

        services.AddCookieOptions<PasskeyCookieOptions>(PasskeyCookieOptions.SectionName)
            .Configure<IOptions<IdentityPasskeyOptions>>((ops, dep) =>
            {
                var depOptions = dep.Value;
                ops.ExpireMinutes = depOptions.AuthenticatorTimeout;
            });
        
        services.AddAuthentication().AddCookie(IdentityConstants.TwoFactorUserIdScheme);

        services.AddOptions<CookieAuthenticationOptions>(IdentityConstants.TwoFactorUserIdScheme)
            .Configure<IOptions<PasskeyCookieOptions>, IOptions<AppCorsOptions>>((ops, dep, cors) =>
            {
                var cookie = dep.Value;

                ops.Cookie.Name = cookie.Name;
                ops.Cookie.Domain = cors.Value.ServerDomain;
                ops.Cookie.Path = cookie.Path;
                ops.Cookie.HttpOnly = cookie.HttpOnly;
                ops.Cookie.SameSite = cookie.SameSite;
                ops.Cookie.SecurePolicy = cookie.Secure
                    ? CookieSecurePolicy.Always
                    : CookieSecurePolicy.SameAsRequest;
                
                ops.Cookie.IsEssential = cookie.IsEssential;

                ops.ExpireTimeSpan = cookie.ExpireMinutes;
                ops.SlidingExpiration = cookie.SlidingExpiration;
            });
    }
}
