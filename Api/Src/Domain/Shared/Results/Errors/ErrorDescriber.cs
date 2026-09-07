using Microsoft.AspNetCore.Identity;

namespace Domain.Shared.Results.Errors;

public abstract class ErrorDescriber
{
    public static Error FromErrors(IEnumerable<IdentityError> errors)
    {
        var code = errors.First().Code;
        return FromCode(code);
    }

    public static Error FromCode(string code)
    {
        return code switch
        {
            _ => Unknown
        };
    }

    
    public static Error Unknown =>
        new FailureError(
            "UNKNOWN_ERROR",
            "An unexpected error occurred. Please try again.");
}