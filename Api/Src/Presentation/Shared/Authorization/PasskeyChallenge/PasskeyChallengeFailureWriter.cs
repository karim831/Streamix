using Microsoft.AspNetCore.Authorization;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Shared.Authorization.PasskeyChallenge;

internal sealed class PasskeyChallengeFailureWriter : IPolicyFailureWriter
{
    public bool CanHandle(AuthorizationPolicy policy) =>
        policy.Requirements.Any(r => r is PasskeyChallengeRequirement);

    public Task WriteAsync(HttpContext context)
    {
        var failure = context.Items[PasskeyChallengeFailure.ItemKey] as PasskeyChallengeFailure
                      ?? PasskeyChallengeFailure.Missing;
        
        return ApiErrorResultWriter.WriteAsync(context, failure.StatusCode, failure.Code, failure.Message);
    }
}