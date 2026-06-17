using SmartStock.Infrastructure.DependencyInjection;

namespace SmartStock.Extentions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration) =>
        ServiceCollectionExtensions.AddInfrastructure(services, configuration);
}
