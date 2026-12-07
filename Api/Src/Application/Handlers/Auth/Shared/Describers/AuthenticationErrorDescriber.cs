using Core.Results.Errors;

namespace Application.Handlers.Auth.Shared.Describers;

public static class AuthenticationErrorDescriber
{
    public static Error EmailNotFound =>
        new NotFoundError(
            "USER_EMAIL_NOT_FOUND",
            "No account exists with this email.");

    public static Error OtpIsInvalid
        => new ValidationError(
            "OTP_INVALID",
            "Verification code is invalid!");
    
    public static Error AuthenticatedUserNotFound =>
        new AuthenticationError(
            "AUTHENTICATED_USER_NOT_FOUND",
            "The authenticated user could not be found.");

    public static Error PasskeyLimitReached =>
        new ValidationError(
            "PASSKEY_LIMIT_REACHED",
            "The maximum number of passkeys for this account has been reached.");

    public static Error PasskeyNotAvailable =>
        new NotFoundError(
            "PASSKEY_NOT_AVAILABLE",
            "This email doesn't have a passkey registered.");
    
    public static Error PasskeyAssertionFailed =>
        new AuthenticationError(
            "PASSKEY_ASSERTION_FAILED",
            "The passkey could not be verified. Please try signing in again.");
}
