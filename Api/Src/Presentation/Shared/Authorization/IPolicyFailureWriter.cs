using Microsoft.AspNetCore.Authorization;

namespace Presentation.Shared.Authorization;

internal interface IPolicyFailureWriter
{
    bool CanHandle(AuthorizationPolicy policy);
    Task WriteAsync(HttpContext context);
}