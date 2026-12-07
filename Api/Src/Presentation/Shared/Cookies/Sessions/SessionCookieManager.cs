using Infrastructure.Cors;
using Microsoft.Extensions.Options;

namespace Presentation.Shared.Cookies.Sessions;

internal sealed class SessionCookieManager(
    IHttpContextAccessor httpContextAccessor,
    IOptions<SessionTokenCookieOptions> options,
    IOptions<AppCorsOptions> corsOptions)
{
    private HttpContext HttpContext =>
        httpContextAccessor.HttpContext
        ?? throw new InvalidOperationException("No active HttpContext.");
    
    private SessionTokenCookieOptions SessionOptions => options.Value;
    
    public void Set(string token, DateTimeOffset? expiresAt) =>
        HttpContext.Response.Cookies.Append(
            SessionTokenCookieOptions.CookieKey,
            token,
            SessionOptions.MapToCookieOptions(corsOptions.Value.ServerDomain, expiresAt));
}
