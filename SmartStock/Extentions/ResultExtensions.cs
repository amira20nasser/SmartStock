using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Common;

namespace SmartStock.Extentions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result.Value);

        return result.Error!.Type switch
        {
            ErrorType.Validation => new BadRequestObjectResult(new ApiErrorResponse(result.Error.Message)),
            ErrorType.NotFound => new NotFoundObjectResult(new ApiErrorResponse(result.Error.Message)),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(new ApiErrorResponse(result.Error.Message)),
            ErrorType.Conflict => new ConflictObjectResult(new ApiErrorResponse(result.Error.Message)),
            _ => new ObjectResult(new ApiErrorResponse(result.Error.Message)) { StatusCode = StatusCodes.Status500InternalServerError }
        };
    }
}

public sealed record ApiErrorResponse(string Message);
