using Domain.Shared.Results;
using Domain.Shared.Results.Errors;
namespace Presentation.Extensions;

public static class ResultExtensions{
    public static IResult Match<TValue>(
        this Result<TValue> result,
        Func<TValue, IResult> onSuccess,
        Func<Error, IResult> onFailure) => result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);

    public static IResult Match(
        this Result result,
        Func<IResult> onSuccess,
        Func<Error, IResult> onFailure) => result.IsSuccess ? onSuccess() : onFailure(result.Error);


    public static IResult ToProblem(this Error error) =>
        Results.Problem(
            title: error.Code,
            detail: error.Description,
            statusCode: MapStatusCode(error.ErrorType),
            extensions: error.Extensions?.ToDictionary()
        );

    private static int MapStatusCode(ErrorType type) =>
        type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
}