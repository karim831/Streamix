using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Infrastructure.Cors;

internal sealed class AppCorsPolicyProvider(IOptions<AppCorsOptions> options)
    : ICorsPolicyProvider
{
    public Task<CorsPolicy?> GetPolicyAsync(HttpContext context, string? policyName)
    {
        var match = options.Value.Match(context.Request.Headers["Origin"].FirstOrDefault());
        if (match is null) return Task.FromResult<CorsPolicy?>(new CorsPolicyBuilder().Build());

        var rule = match.Rule;
        var builder = new CorsPolicyBuilder().WithOrigins(match.Origin).WithMethods(rule.Methods);

        if (rule.Headers.Contains("*", StringComparer.Ordinal)) builder.AllowAnyHeader();
        else if (rule.Headers.Length > 0) builder.WithHeaders(rule.Headers);

        if (rule.ExposedHeaders.Length > 0) builder.WithExposedHeaders(rule.ExposedHeaders);
        if (rule.AllowCredentials) builder.AllowCredentials();
        builder.SetPreflightMaxAge(TimeSpan.FromMinutes(options.Value.PreflightMaxAgeMinutes));

        return Task.FromResult<CorsPolicy?>(builder.Build());
    }
}