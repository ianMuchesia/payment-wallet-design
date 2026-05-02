using Shared.Kernel;

namespace Identity.API.Utilities;

public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok();
        }

        return MapFailure(result.Error);
    }

    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        return MapFailure(result.Error);
    }

    public static IResult ToCreatedResult<T>(this Result<T> result, string location)
    {
        if (result.IsSuccess)
        {
            return Results.Created(location, result.Value);
        }

        return MapFailure(result.Error);
    }

    private static IResult MapFailure(Error error)
    {
        return error.Type switch
        {
            ErrorType.Validation => Results.BadRequest(new { error.Code, error.Description }),
            ErrorType.Unauthorized => Results.Unauthorized(),
            ErrorType.Conflict => Results.Conflict(new { error.Code, error.Description }),
            ErrorType.NotFound => Results.NotFound(new { error.Code, error.Description }),
            _ => Results.BadRequest(new { error.Code, error.Description })
        };
    }
}