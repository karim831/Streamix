using Core.Results;
using Core.Results.Errors;
using Microsoft.AspNetCore.Http.HttpResults;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Shared.Results;

public static class ResultExtensions{

    public static Results<TSuccess, TFailure> Match<TSuccess, TFailure>(
        this Result result,
        Func<TSuccess> onSuccess,
        Func<Error, TFailure> onFailure)
        where TSuccess : IResult
        where TFailure : IResult =>
        result.IsSuccess
            ? onSuccess()
            : onFailure(result.Error);
    
    
    public static Results<TSuccess, TFailure> Match<TValue, TSuccess, TFailure>(
        this Result<TValue> result,
        Func<TSuccess> onSuccess,
        Func<Error, TFailure> onFailure)
        where TSuccess : IResult
        where TFailure : IResult =>
        result.IsSuccess
            ? onSuccess()
            : onFailure(result.Error);

    public static JsonHttpResult<ApiErrorResult> ToProblem(this Error error)
    {
        var status = MapStatusCode(error.ErrorType);

        var response = new ApiErrorResult
        {
            Title = error.Code,
            Detail = error.Description,
            Status = status,
            Extensions = error.Extensions
        };

        return TypedResults.Json(response, statusCode: status);
    }
    
    
    private static int MapStatusCode(ErrorType type) =>
        type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Authentication => StatusCodes.Status401Unauthorized,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };
}