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
        services.AddDbContext<OrderDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddHttpClient<IInventoryReservationGateway, ProductsInventoryReservationGateway>(client =>
            client.BaseAddress = new Uri(
                configuration["PRODUCTS_SERVICE_URL"] ?? "http://localhost:8082"));
        return services;
    }
}
