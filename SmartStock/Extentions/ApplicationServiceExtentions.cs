using SmartStock.Application.DependencyInjection;

namespace SmartStock.Extentions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddApplicationServices();

        services.AddAuthorization(options =>
        {
            // options.AddPolicy("CanManageProducts", policy =>
            //     policy.RequireClaim("permission", Permissions.ManageProducts));
        });

        return services;
    }
}
