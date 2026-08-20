using Domain.Shared.Results.Errors;

namespace Domain.Shared.Results;

public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        switch (isSuccess)
        {
            case true when error != Error.None:
                throw new InvalidOperationException("Success result cannot have an error");
            case false when error == Error.None:
                throw new InvalidOperationException("Failure result must have an error");
            default:
                IsSuccess = isSuccess;
                Error = error;
                break;
        }
    }

    public bool IsSuccess {get;}
    public bool IsFailure => !IsSuccess;
    public Error Error {get;}

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);

    public static implicit operator Result(Error error) => 
        Failure(error);
}

public class Result<TValue>(TValue? value, Error error) : Result(error == Error.None, error)
{
    public TValue Value => IsSuccess
        ? value!
        : throw new InvalidOperationException("The value of a failure result can't be accessed.");

    
    public static Result<TValue> Success(TValue value) => new(value, Error.None);
    public new static Result<TValue> Failure(Error error) => new(default, error);
    
    public static implicit operator Result<TValue>(Error error) => 
        Failure(error);
    
    public static implicit operator Result<TValue>(TValue value) => 
        Success(value);
}