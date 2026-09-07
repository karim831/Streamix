namespace Presentation.Configurations.Cookies;

public abstract class BaseCookieOptions
{
    public string? Domain { get; init; }
    public bool HttpOnly { get; init; } = true;
    public bool Secure { get; init; }
    public SameSiteMode SameSite { get; init; } = SameSiteMode.Strict;
    public string? Path { get; init; } = "/";

    public CookieOptions MapToCookieOptions(DateTime? expiresAt) => new()
    {
        Domain = Domain,
        HttpOnly = HttpOnly,
        Secure = Secure,
        SameSite = SameSite,
        Path = Path,
        Expires = expiresAt
    };
}