using System.Security.Claims;
using Application.Shared.Contracts.Authentication.Contexts;
using Infrastructure.Auth.Jwts;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Auth.Contexts;

internal sealed class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public Guid UserId => GetGuidClaim(AppClaimTypes.NameIdentifier);
    
    private ClaimsPrincipal GetUser()
    {
        var user = httpContextAccessor.HttpContext?.User
                   ?? throw new InvalidOperationException("No active HTTP context.");

        return user;
    }
    
    private string GetRequiredClaim(string claimType)
    {
        var user = GetUser(); 
            
        return user.FindFirstValue(claimType) 
               ?? throw new InvalidOperationException($"Required claim '{claimType}' is missing.");
    }

    private Guid GetGuidClaim(string claimType)
    {
        var claim = GetRequiredClaim(claimType);

        if(!Guid.TryParse(claim, out Guid result))
            throw new InvalidOperationException(
                $"Claim '{claimType}' contains an invalid GUID.");

        return result;
    }
}