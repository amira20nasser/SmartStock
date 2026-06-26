

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Exceptions;

namespace SmartStock.Exceptions
{
    public sealed class GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService)
        : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService = problemDetailsService;
        private readonly ILogger _logger = logger;
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception,"An error occurred: {Message}", exception.Message);

            var problemDetails = new ProblemDetails
            {
                Instance = httpContext.Request.Path
            };

            switch (exception)
            {
                case ValidationException ex:
                    problemDetails.Title = "Validation Error";
                    problemDetails.Status = StatusCodes.Status400BadRequest;
                    problemDetails.Detail = ex.Message;
                    problemDetails.Extensions["errors"] = ex.Errors;
                    break;

                case NotFoundException ex:
                    problemDetails.Title = "Resource Not Found";
                    problemDetails.Status = StatusCodes.Status404NotFound;
                    problemDetails.Detail = ex.Message;
                    break;

                case UnauthorizedException ex:
                    problemDetails.Title = "Unauthorized";
                    problemDetails.Status = StatusCodes.Status401Unauthorized;
                    problemDetails.Detail = ex.Message;
                    break;

                case ForbiddenException ex:
                    problemDetails.Title = "Forbidden";
                    problemDetails.Status = StatusCodes.Status403Forbidden;
                    problemDetails.Detail = ex.Message;
                    break;

                case ConflictException ex:
                    problemDetails.Title = "Conflict";
                    problemDetails.Status = StatusCodes.Status409Conflict;
                    problemDetails.Detail = ex.Message;
                    break;

          

                default:
                    problemDetails.Title = "Internal Server Error";
                    problemDetails.Status = StatusCodes.Status500InternalServerError;
                    problemDetails.Detail = "An unexpected error occurred.";
                    break;
            }

            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
            httpContext.Response.StatusCode = problemDetails.Status.Value;
            //await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            // .Net 10 
            await _problemDetailsService.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });
            return true;
        }
    }
}
