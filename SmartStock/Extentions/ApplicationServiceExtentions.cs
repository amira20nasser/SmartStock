namespace SmartStock.Extentions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddControllers();
            return services;
        }
    }
}
