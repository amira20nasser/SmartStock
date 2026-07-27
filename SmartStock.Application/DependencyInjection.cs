using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.Mapping;
using SmartStock.Application.Services.Auth;
using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.Services;

namespace SmartStock.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        ///only Application services are registered here.
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<ISetupService, SetupService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IWarehouseService, WarehouseService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddAutoMapper(cfg => { }, typeof(AuthProfile));

        return services;
    }
}
