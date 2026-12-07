using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Cors;

internal sealed record ParsedOrigin(string Scheme, string Host, int Port, bool Wildcard)
{
    public bool Matches(Uri origin) =>
        origin.Scheme == Scheme &&
        origin.Port == Port &&
        (Wildcard
            ? origin.Host.EndsWith("." + Host, StringComparison.OrdinalIgnoreCase)
            : origin.Host.Equals(Host, StringComparison.OrdinalIgnoreCase));

    public static bool TryParse(string? pattern, [NotNullWhen(true)] out ParsedOrigin? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(pattern) || pattern != pattern.Trim() || pattern.Contains('*') ||
            pattern.EndsWith("/", StringComparison.Ordinal)) return false;

        if (!Uri.TryCreate(pattern, UriKind.Absolute, out var uri) || !IsPlainOrigin(uri) ||
            HasExplicitDefaultPort(pattern, uri)) return false;

        result = new ParsedOrigin(uri.Scheme, uri.Host, uri.Port, Wildcard: false);
        return true;
    }

    public static bool TryParseConcrete(string? origin, [NotNullWhen(true)] out Uri? uri)
    {
        uri = null;
        return TryParse(origin, out _) && Uri.TryCreate(origin, UriKind.Absolute, out uri);
    }

    private static bool HasExplicitDefaultPort(string origin, Uri uri)
    {
        var authorityStart = origin.IndexOf("://", StringComparison.Ordinal) + 3;
        var authorityEnd = origin.IndexOfAny(['/', '?', '#'], authorityStart);
        var authority = authorityEnd < 0 ? origin[authorityStart..] : origin[authorityStart..authorityEnd];
        var portSeparator = authority.StartsWith("[", StringComparison.Ordinal)
            ? authority.IndexOf(']') + 1
            : authority.LastIndexOf(':');
        if (portSeparator < 0 || portSeparator == authority.Length - 1 || authority[portSeparator] != ':')
            return false;

        return int.TryParse(authority[(portSeparator + 1)..], out var port) &&
               (uri.Scheme == Uri.UriSchemeHttp && port == 80 ||
                uri.Scheme == Uri.UriSchemeHttps && port == 443);
    }

    private static bool IsPlainOrigin(Uri u) =>
        u.Scheme is "http" or "https" && u.PathAndQuery == "/" &&
        u.Fragment.Length == 0 && u.UserInfo.Length == 0;
}
