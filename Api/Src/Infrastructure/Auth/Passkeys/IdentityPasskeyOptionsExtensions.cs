using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Auth.Passkeys;

public static class IdentityPasskeyOptionsExtensions
{
    extension(IdentityPasskeyOptions)
    {
        public static string SectionName => "Identity:Passkey";
    }
}