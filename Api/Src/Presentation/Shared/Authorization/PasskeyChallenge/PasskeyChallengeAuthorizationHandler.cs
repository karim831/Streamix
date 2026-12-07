using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Presentation.Shared.Authorization.PasskeyChallenge;

internal sealed class PasskeyChallengeAuthorizationHandler
    : AuthorizationHandler<PasskeyChallengeRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PasskeyChallengeRequirement requirement)
    {
        if (context.Resource is not HttpContext httpContext)
        {
            context.Fail();
            return;
        }

        var result = await httpContext.AuthenticateAsync(IdentityConstants.TwoFactorUserIdScheme);
        
        if (
            !result.Succeeded || 
            !result.Properties!.Items.TryGetValue(PasskeyChallengeKeys.PasskeyOperationKey, out var operation))
        {
            Fail(context, httpContext, PasskeyChallengeFailure.Missing);
            return;
        }

        if (!string.Equals(operation, requirement.ExpectedOperation, StringComparison.Ordinal))
        {
            Fail(context, httpContext, PasskeyChallengeFailure.WrongOperation);
            return;
        }
        

        context.Succeed(requirement);
    }
    
    private static void Fail(
        AuthorizationHandlerContext context,
        HttpContext httpContext,
        PasskeyChallengeFailure failure)
    {
        httpContext.Items[PasskeyChallengeFailure.ItemKey] = failure;
        context.Fail();
    }
}