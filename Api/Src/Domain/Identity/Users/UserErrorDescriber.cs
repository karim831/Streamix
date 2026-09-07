using Domain.Shared.Results.Errors;
using Microsoft.AspNetCore.Identity;

namespace Domain.Identity.Users;

public class UserErrorDescriber
{
    public new static Error FromErrors(IEnumerable<IdentityError> errors)
    {
        var code = errors.First().Code;
        return FromCode(code);
    }

    public new static Error FromCode(string code)
    {
        return code switch
        {
            nameof(IdentityErrorDescriber.DuplicateUserName) => EmailAlreadyExists,
            nameof(IdentityErrorDescriber.DuplicateEmail) => EmailAlreadyExists,
            _ => ErrorDescriber.FromCode(code)
        };
    }
    
    public static Error EmailAlreadyExists =>
        new ConflictError(
            "USER_EMAIL_EXISTS",
            "An account with this email already exists.");

    public static Error OtpIsInvalid
        => new ValidationError(
            "OTP_INVALID",
            "Verification code is invalid!");
}