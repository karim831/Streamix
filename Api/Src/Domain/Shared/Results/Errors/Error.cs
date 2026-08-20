namespace Domain.Shared.Results.Errors;

public abstract record Error(string Code, string Description)
{
    public static Error None => new ErrorNone();
    
    public abstract ErrorType ErrorType {get;}
    public virtual IReadOnlyDictionary<string, object?>? Extensions => null;

    private record ErrorNone() : Error("", "")
    {
        public override ErrorType ErrorType => ErrorType.None;
    }
}

public sealed record ConflictError(string Code, string Description) : Error(Code, Description)
{
    public override ErrorType ErrorType => ErrorType.Conflict;
}


public sealed record FailureError(string Code, string Description) : Error(Code, Description)
{
    public override ErrorType ErrorType => ErrorType.Failure;
}

public sealed record AuthenticationError(string Code, string Description) : Error(Code, Description)
{
    public override ErrorType ErrorType => ErrorType.Authentication;
}

public record ValidationError(string Code, string Description) : Error(Code, Description)
{
    public override ErrorType ErrorType => ErrorType.Validation;
}

public sealed record ValidationProblemError(IReadOnlyDictionary<string, string[]> ValidationProblems): 
    ValidationError("VALIDATION_ERROR", "One or more fields are invalid")
{
    public override IReadOnlyDictionary<string, object?>? Extensions => new Dictionary<string, object?>()
    {
        ["errors"] = ValidationProblems
    };
}
