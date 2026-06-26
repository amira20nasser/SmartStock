using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Common;

namespace SmartStock.Extentions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result.Value);

        return MapError(result.Error!);
    }

    public static IActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
            return new NoContentResult();

        return MapError(result.Error!);
    }

    private static IActionResult MapError(Error error) => error.Type switch
    {
        ErrorType.Validation => new BadRequestObjectResult(new ApiErrorResponse(error.Message)),
        ErrorType.NotFound => new NotFoundObjectResult(new ApiErrorResponse(error.Message)),
        ErrorType.Unauthorized => new UnauthorizedObjectResult(new ApiErrorResponse(error.Message)),
        ErrorType.Conflict => new ConflictObjectResult(new ApiErrorResponse(error.Message)),
        _ => new ObjectResult(new ApiErrorResponse(error.Message)) { StatusCode = StatusCodes.Status500InternalServerError }
    };
}

public sealed record ApiErrorResponse(string Message);
