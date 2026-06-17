using SmartStock.Domain.Constants;

namespace SmartStock.Extentions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddControllers();

            services.AddAuthorization(op =>
            {
                //op.AddPolicy("CanManageProducts",policy=>policy.RequireClaim("permission",Permissions.ManageProducts));

                //op.AddPolicy("CanViewReports", policy => policy.RequireClaim("permission", Permissions.ViewReports));
            });
            return services;
        }
    }
}
