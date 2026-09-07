using Domain.Shared.Results.Errors;

namespace Application.Shared.Contracts.Authentication.Otps;

public abstract class OtpErrorDescriber
{
    public static Error OtpInvalid =>
        new ValidationError(
            "OTP_INVALID",
            "The provided otp is invalid.");
}