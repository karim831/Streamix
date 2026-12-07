using Application.Handlers.Auth.Shared.Describers;
using Core.Results.Errors;

namespace Infrastructure.Auth.Passkeys;

public static class AuthenticationErrorDescriberExtensions
{
    extension(AuthenticationErrorDescriber)
    {
        public static Error PasskeyAttestationFailed =>
            new ValidationError(
                "PASSKEY_ATTESTATION_FAILED",
                "The passkey could not be verified. Please try registering it again.");
    }
}