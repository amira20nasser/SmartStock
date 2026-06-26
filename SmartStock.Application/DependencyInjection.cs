using Microsoft.Extensions.DependencyInjection;
using SmartStock.Application.Interfaces;
using SmartStock.Application.Services;

namespace SmartStock.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        ///only Application services are registered here.
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}