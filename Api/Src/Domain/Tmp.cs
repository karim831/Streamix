using Domain.Shared.Results.Errors;
using Microsoft.AspNetCore.Identity;

namespace Domain;

public static class Tmp
{
    public static Error FromCode(string code)
    {
        return code switch
        {
            nameof(IdentityErrorDescriber.DefaultError) => Unknown,
            nameof(IdentityErrorDescriber.ConcurrencyFailure) => ConcurrencyFailure,

            nameof(IdentityErrorDescriber.PasswordMismatch) => PasswordMismatch,
            nameof(IdentityErrorDescriber.InvalidToken) => InvalidToken,
            nameof(IdentityErrorDescriber.RecoveryCodeRedemptionFailed) => RecoveryCodeRedemptionFailed,

            nameof(IdentityErrorDescriber.LoginAlreadyAssociated) => LoginAlreadyAssociated,

            nameof(IdentityErrorDescriber.InvalidUserName) => InvalidUsername,
            nameof(IdentityErrorDescriber.InvalidEmail) => InvalidEmail,

            nameof(IdentityErrorDescriber.DuplicateUserName) => UsernameAlreadyExists,
            nameof(IdentityErrorDescriber.DuplicateEmail) => EmailAlreadyExists,

            nameof(IdentityErrorDescriber.InvalidRoleName) => InvalidRoleName,
            nameof(IdentityErrorDescriber.DuplicateRoleName) => RoleAlreadyExists,

            nameof(IdentityErrorDescriber.UserAlreadyHasPassword) => UserAlreadyHasPassword,
            nameof(IdentityErrorDescriber.UserLockoutNotEnabled) => UserLockoutNotEnabled,

            nameof(IdentityErrorDescriber.UserAlreadyInRole) => UserAlreadyInRole,
            nameof(IdentityErrorDescriber.UserNotInRole) => UserNotInRole,

            nameof(IdentityErrorDescriber.PasswordTooShort) => PasswordTooShort,
            nameof(IdentityErrorDescriber.PasswordRequiresUniqueChars) => PasswordRequiresUniqueChars,
            nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric) => PasswordRequiresNonAlphanumeric,
            nameof(IdentityErrorDescriber.PasswordRequiresDigit) => PasswordRequiresDigit,
            nameof(IdentityErrorDescriber.PasswordRequiresLower) => PasswordRequiresLower,
            nameof(IdentityErrorDescriber.PasswordRequiresUpper) => PasswordRequiresUpper,

            _ => Unknown
        };
    }
    
    // General
    public static Error Unknown =>
        new FailureError(
            "USER_UNKNOWN_ERROR",
            "An unexpected error occurred.");

    public static Error ConcurrencyFailure =>
        new FailureError(
            "USER_CONCURRENCY_FAILURE",
            "The user was modified by another operation. Please try again.");

    // Authentication
    public static Error InvalidCredentials =>
        new AuthenticationError(
            "INVALID_CREDENTIALS",
            "The email or password is incorrect.");

    public static Error InvalidToken =>
        new AuthenticationError(
            "INVALID_TOKEN",
            "The provided token is invalid.");

    public static Error RecoveryCodeRedemptionFailed =>
        new AuthenticationError(
            "RECOVERY_CODE_REDEMPTION_FAILED",
            "The recovery code is invalid or has already been used.");

    // Conflicts
    public static Error EmailAlreadyExists =>
        new ConflictError(
            "USER_EMAIL_EXISTS",
            "An account with this email already exists.");

    public static Error UsernameAlreadyExists =>
        new ConflictError(
            "USER_USERNAME_EXISTS",
            "This username is already taken.");

    public static Error LoginAlreadyAssociated =>
        new ConflictError(
            "LOGIN_ALREADY_ASSOCIATED",
            "This external login is already associated with another account.");

    public static Error RoleAlreadyExists =>
        new ConflictError(
            "ROLE_ALREADY_EXISTS",
            "A role with this name already exists.");

    public static Error UserAlreadyHasPassword =>
        new ConflictError(
            "USER_ALREADY_HAS_PASSWORD",
            "This user already has a password.");

    public static Error UserAlreadyInRole =>
        new ConflictError(
            "USER_ALREADY_IN_ROLE",
            "The user is already assigned to this role.");

    // Validation
    public static Error InvalidEmail =>
        new ValidationError(
            "INVALID_EMAIL",
            "The email address is invalid.");

    public static Error InvalidUsername =>
        new ValidationError(
            "INVALID_USERNAME",
            "The username is invalid.");

    public static Error InvalidRoleName =>
        new ValidationError(
            "INVALID_ROLE_NAME",
            "The role name is invalid.");

    public static Error UserNotInRole =>
        new ValidationError(
            "USER_NOT_IN_ROLE",
            "The user is not assigned to this role.");

    public static Error UserLockoutNotEnabled =>
        new ValidationError(
            "USER_LOCKOUT_NOT_ENABLED",
            "Lockout is not enabled for this user.");

    // Password validation
    public static Error PasswordMismatch =>
        new ValidationError(
            "PASSWORD_MISMATCH",
            "The password is incorrect.");

    public static Error PasswordTooShort =>
        new ValidationError(
            "PASSWORD_TOO_SHORT",
            "The password is too short.");

    public static Error PasswordRequiresDigit =>
        new ValidationError(
            "PASSWORD_REQUIRES_DIGIT",
            "The password must contain at least one digit.");

    public static Error PasswordRequiresLower =>
        new ValidationError(
            "PASSWORD_REQUIRES_LOWER",
            "The password must contain at least one lowercase letter.");

    public static Error PasswordRequiresUpper =>
        new ValidationError(
            "PASSWORD_REQUIRES_UPPER",
            "The password must contain at least one uppercase letter.");

    public static Error PasswordRequiresNonAlphanumeric =>
        new ValidationError(
            "PASSWORD_REQUIRES_NON_ALPHANUMERIC",
            "The password must contain at least one non-alphanumeric character.");

    public static Error PasswordRequiresUniqueChars =>
        new ValidationError(
            "PASSWORD_REQUIRES_UNIQUE_CHARS",
            "The password does not contain enough unique characters.");
    
}