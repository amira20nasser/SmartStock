using SmartStock.Configurations;

namespace SmartStock.Extensions
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var options = configuration
                .GetSection(DatabaseOptions.SectionName)
                .Get<DatabaseOptions>()!;

            services.Configure<DatabaseOptions>(
                configuration.GetSection(DatabaseOptions.SectionName));

            //services.AddDbContext<AppDbContext>(db =>
            //{
            //    db.UseSqlServer(options.ConnectionString);

            //    db.EnableDetailedErrors(options.EnableDetailedErrors);

            //    db.EnableSensitiveDataLogging(options.EnableSensitiveDataLogging);
            //});

            return services;
        }
    }
}
