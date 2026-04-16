using Microsoft.Extensions.DependencyInjection;
using StockManager.Application.Interfaces;
using StockManager.Application.Services;

namespace StockManager.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IStockMovementService, StockMovementService>();
        return services;
    }
}

