using Microsoft.AspNetCore.Diagnostics;
using SmartStock.Exceptions;

namespace SmartStock.Extensions;

public static class ExceptionExtensions
{
    public static IServiceCollection AddExceptionHandling(
        this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddProblemDetails();

        return services;
    }
}