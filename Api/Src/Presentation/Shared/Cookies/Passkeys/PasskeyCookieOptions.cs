
using Presentation.Shared.Cookies.Options;

namespace Presentation.Shared.Cookies.Passkeys;

public sealed class PasskeyCookieOptions : BaseCookieOptions
{
    public new const string SectionName = "Cookies:Passkey";

    public string Name { get; init; } = "Streamix.PasskeyState";
    
    public TimeSpan ExpireMinutes { get; set; }
    public bool SlidingExpiration { get; init; } = false;
}