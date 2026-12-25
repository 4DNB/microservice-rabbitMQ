using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductsService.Application;
using ProductsService.Infrastructure;

namespace ProductsService.Api.DependencyInjection;

public static class ProductsServiceCollectionExtensions
{
    public static IServiceCollection AddProductsApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers();
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()));
        services.AddScoped<IProductsApplicationService, ProductsApplicationService>();
        services.AddProductsInfrastructure(configuration);

        return services;
    }
}
