namespace Infrastructure.Cors;

public sealed class AppCorsOptions
{
    public const string SectionName = "Cors";

    public string ServerDomain { get; init; } = null!;
    public int PreflightMaxAgeMinutes { get; init; } = 10;
    public IReadOnlyList<CorsOriginOptions> Origins { get; init; } = [];

    public sealed record OriginMatch(CorsOriginOptions Rule, string Origin);

    public OriginMatch? Match(string? origin)
    {
        if (!ParsedOrigin.TryParseConcrete(origin, out var uri)) return null;

        foreach (var rule in Origins)
            if (rule.Parsed?.Matches(uri) == true)
                return new OriginMatch(rule, uri.GetLeftPart(UriPartial.Authority));

        return null;
    }

    public bool CoversHost(string host) =>
        host.Equals(ServerDomain, StringComparison.OrdinalIgnoreCase) ||
        host.EndsWith("." + ServerDomain, StringComparison.OrdinalIgnoreCase);

    public IEnumerable<string> GetErrors()
    {
        var hasDomain = !string.IsNullOrWhiteSpace(ServerDomain);
        if (!hasDomain) yield return "Cors:ServerDomain is required.";
        if (PreflightMaxAgeMinutes < 0)
            yield return "Cors:PreflightMaxAgeMinutes must be zero or greater.";
        if (Origins.Count == 0)
        {
            yield return "Cors:Origins must contain at least one origin.";
            yield break;
        }

        var knownMethods = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "GET", "POST", "PUT", "PATCH", "DELETE", "HEAD", "OPTIONS", "TRACE", "CONNECT"
        };
        var seenOrigins = new HashSet<(string Scheme, string Host, int Port)>();

        for (var index = 0; index < Origins.Count; index++)
        {
            var o = Origins[index];
         
            if (string.IsNullOrWhiteSpace(o.Origin))
            {
                yield return $"Cors:Origins:{index}:Origin is required.";
                continue;
            }

            if (o.Origin.Contains('*'))
            {
                yield return $"Cors:Origins:{index}:Origin must not contain a wildcard.";
                continue;
            }

            if (o.Origin.EndsWith("/", StringComparison.Ordinal))
            {
                yield return $"Cors:Origins:{index}:Origin must not end with a slash.";
                continue;
            }

            if (!ParsedOrigin.TryParse(o.Origin, out var p))
            {
                yield return $"Cors:Origins:{index}:Origin '{o.Origin}' is invalid. Use a scheme and host without a path or explicit default port.";
                continue;
            }

            if (!seenOrigins.Add((p.Scheme, p.Host.ToLowerInvariant(), p.Port)))
                yield return $"Cors:Origins:{index}:Origin '{o.Origin}' duplicates another configured origin.";

            if (hasDomain && !CoversHost(p.Host))
                yield return $"'{o.Origin}' is not under ServerDomain '{ServerDomain}'.";

            if (o.Methods.Length == 0 || o.Methods.Any(string.IsNullOrWhiteSpace))
                yield return $"'{o.Origin}' must list at least one method.";
            else
                foreach (var method in o.Methods.Where(method => !knownMethods.Contains(method)))
                    yield return $"'{o.Origin}' has unknown CORS method '{method}'.";

            if (o.AllowPasskeys && !o.AllowCredentials)
                yield return $"'{o.Origin}' has AllowPasskeys but not AllowCredentials " +
                             "(the challenge cookie needs credentials).";

        }
    }
}
