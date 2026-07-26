using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartStock.Application.Abstractions.Identity;
using SmartStock.Domain.Configurations;
using SmartStock.Domain.Entities.Auth;
using SmartStock.Domain.Repo;
using SmartStock.Infrastructure.Persistence.Data.Context;
using SmartStock.Infrastructure.Repo;
using SmartStock.Infrastructure.Services.Identity;
using SmartStock.Infrastructure.Services.Security;

namespace SmartStock.Infrastructure;

public static class ServiceCollectionExtensions
{

    public static class DependencyInjection
    {
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(
         configuration.GetSection(DatabaseOptions.SectionName));

        var databaseOptions = configuration
            .GetSection(DatabaseOptions.SectionName)
            .Get<DatabaseOptions>()
            ?? throw new InvalidOperationException("Database configuration is missing.");

        services.AddDbContext<SmartStockDbContext>(options =>
        {
            options.UseSqlServer(
                databaseOptions.ConnectionString,
                sqlOptions =>
                {
                    sqlOptions.CommandTimeout(databaseOptions.CommandTimeoutSeconds);
                });

            if (databaseOptions.EnableSensitiveDataLogging)
                options.EnableSensitiveDataLogging();

            if (databaseOptions.EnableDetailedErrors)
                options.EnableDetailedErrors();
        });

            //services.AddScoped<IUnitOfWork, UnitOfWork>();

        services
            .AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<SmartStockDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IAccessTokenProvider, JwtProvider>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

}
