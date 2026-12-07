using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Presentation.Shared.Authorization;

internal sealed class PolicyAwareMiddlewareResultHandler(IEnumerable<IPolicyFailureWriter> writers)
    : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _default = new();

    public async Task HandleAsync(RequestDelegate next, HttpContext context,
        AuthorizationPolicy policy, PolicyAuthorizationResult result)
    {
        if (result.Forbidden)
        {
            var writer = writers.FirstOrDefault(w => w.CanHandle(policy));
            if (writer is not null)
            {
                await writer.WriteAsync(context);
                return;
            }
        }

        await _default.HandleAsync(next, context, policy, result);
    }
}