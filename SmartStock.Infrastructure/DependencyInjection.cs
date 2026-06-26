using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace SmartStock.Infrastructure
{ 

    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // only Infrastructure services belong here.
            //services.AddDbContext<AppDbContext>(options =>
            //{
            //    options.UseSqlServer(
            //        configuration.GetConnectionString("DefaultConnection"));
            //});

            //services.AddScoped<IProductRepository, ProductRepository>();

            //services.AddScoped<IUnitOfWork, UnitOfWork>();

            //services.AddScoped<IJwtProvider, JwtProvider>();

            //services.AddScoped<IEmailService, EmailService>();
            return services;
        }
    }
}
