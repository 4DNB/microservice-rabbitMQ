using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application;
using OrderService.Infrastructure;

namespace OrderService.Api.DependencyInjection;

public static class OrderServiceCollectionExtensions
{
    public static IServiceCollection AddOrderApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers();
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()));
        services.AddScoped<IOrderApplicationService, OrderApplicationService>();
        services.AddOrderInfrastructure(configuration);

        return services;
    }
}
