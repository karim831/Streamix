using Domain.Shared.Results.Errors;
using Microsoft.AspNetCore.Identity;

namespace Domain.Users;

public class UserErrorDescriber : ErrorDescriber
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
            nameof(IdentityErrorDescriber.PasswordMismatch) => InvalidCredentials,
            nameof(IdentityErrorDescriber.InvalidUserName) => InvalidCredentials,
            nameof(IdentityErrorDescriber.InvalidEmail) => InvalidCredentials,
            nameof(IdentityErrorDescriber.DuplicateUserName) => UsernameAlreadyExists,
            nameof(IdentityErrorDescriber.DuplicateEmail) => EmailAlreadyExists,
            nameof(IdentityErrorDescriber.UserAlreadyHasPassword) => UserAlreadyHasPassword,
            _ => ErrorDescriber.FromCode(code)
        };
    }
    

    // Authentication
    public static Error InvalidCredentials =>
        new AuthenticationError(
            "INVALID_CREDENTIALS",
            "The email or password is incorrect.");
    
    // Conflicts
    public static Error EmailAlreadyExists =>
        new ConflictError(
            "USER_EMAIL_EXISTS",
            "An account with this email already exists.");

    public static Error UsernameAlreadyExists =>
        new ConflictError(
            "USER_USERNAME_EXISTS",
            "This username is already taken.");
    
    public static Error UserAlreadyHasPassword =>
        new ConflictError(
            "USER_ALREADY_HAS_PASSWORD",
            "This user already has a password.");
    
}