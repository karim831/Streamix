using Microsoft.AspNetCore.Identity;

namespace Domain.Shared.Results.Errors;

public abstract class ErrorDescriber
{
    protected static Error FromErrors(IEnumerable<IdentityError> errors)
    {
        var code = errors.First().Code;
        return FromCode(code);
    }

    protected static Error FromCode(string code)
    {
        return code switch
        {
            nameof(IdentityErrorDescriber.ConcurrencyFailure) => ConcurrencyFailure,
            _ => Unknown
        };
    }

    
    protected static Error Unknown =>
        new FailureError(
            "UNKNOWN_ERROR",
            "An unexpected error occurred. Please try again.");


    protected static Error ConcurrencyFailure =>
        new FailureError(
            "CONCURRENCY_FAILURE",
            "Optimistic concurrency failure, object has been modified.");
}