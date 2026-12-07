using System.ComponentModel.DataAnnotations;

namespace Presentation.Shared.Cookies.Options;

public abstract class BaseCookieOptions
{
    public const string SectionName = "Cookies:Defaults";
    
    public bool HttpOnly { get; init; } = true;
    public bool Secure { get; init; }
    public SameSiteMode SameSite { get; init; } = SameSiteMode.Strict;
    
    [RegularExpression("^/.*", ErrorMessage = "Path must start with '/'.")]
    public string? Path { get; init; } = "/";
    
    public bool IsEssential { get; init; } = true;

    public CookieOptions MapToCookieOptions(string domain, DateTimeOffset? expiresAt) => new()
    {
        Domain = domain,
        HttpOnly = HttpOnly,
        Secure = Secure,
        SameSite = SameSite,
        Path = Path,
        IsEssential = IsEssential,
        Expires = expiresAt
        
    };
}
