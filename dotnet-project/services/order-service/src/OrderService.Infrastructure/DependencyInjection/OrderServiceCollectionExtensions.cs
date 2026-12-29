using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application;

namespace OrderService.Infrastructure;

public static class OrderServiceCollectionExtensions
{
    public static IServiceCollection AddOrderInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["ORDER_DB_URL"]
            ?? throw new InvalidOperationException("ORDER_DB_URL must be configured.");
        if (string.IsNullOrWhiteSpace(configuration["INVENTORY_SERVICE_API_KEY"]))
            throw new InvalidOperationException("INVENTORY_SERVICE_API_KEY must be configured.");

        var productsServiceUrl = configuration["PRODUCTS_SERVICE_URL"] ?? "http://localhost:8082";
        if (!Uri.TryCreate(productsServiceUrl, UriKind.Absolute, out var baseAddress))
            throw new InvalidOperationException("PRODUCTS_SERVICE_URL must be an absolute URI.");

        services.AddDbContext<OrderDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddHttpClient<IInventoryReservationGateway, ProductsInventoryReservationGateway>(client =>
            client.BaseAddress = baseAddress);
        return services;
    }
}
