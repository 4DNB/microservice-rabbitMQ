using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductsService.Application;

namespace ProductsService.Infrastructure;

public static class ProductsServiceCollectionExtensions
{
    public static IServiceCollection AddProductsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["PRODUCT_DB_URL"]
            ?? throw new InvalidOperationException("PRODUCT_DB_URL must be configured.");
        services.AddDbContext<ProductDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IProductRepository, ProductRepository>();
        return services;
    }
}
