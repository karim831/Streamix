using Presentation.Shared.Cookies.Options;

namespace Presentation.Shared.Cookies.Sessions;

public sealed class SessionTokenCookieOptions : BaseCookieOptions
{
    public new const string SectionName = "Cookies:SessionToken";
    public const string CookieKey = "session";
}