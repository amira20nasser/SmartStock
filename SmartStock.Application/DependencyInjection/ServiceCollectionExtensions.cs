using Microsoft.Extensions.DependencyInjection;
using SmartStock.Application.Abstractions;
using SmartStock.Application.Services;

namespace SmartStock.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
