using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductsService.Application;
using ProductsService.Api.Health;
using ProductsService.Infrastructure;

namespace ProductsService.Api.Extensions;

public static class ProductsServiceCollectionExtensions
{
    public static IServiceCollection AddProductsApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration["INVENTORY_SERVICE_API_KEY"]))
            throw new InvalidOperationException("INVENTORY_SERVICE_API_KEY must be configured.");

        services.AddControllers();
        services.AddHealthChecks()
            .AddCheck<ProductDbHealthCheck>("database");
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()));
        services.AddScoped<IQueryHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>>, GetAllProductsQueryHandler>();
        services.AddScoped<IQueryHandler<GetProductByIdQuery, ProductDto?>, GetProductByIdQueryHandler>();
        services.AddScoped<ICommandHandler<CreateProductCommand, ProductDto>, CreateProductCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateProductCommand, ProductDto?>, UpdateProductCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteProductCommand, bool>, DeleteProductCommandHandler>();
        services.AddScoped<ICommandHandler<ReserveInventoryCommand, InventoryReservationResult>, ReserveInventoryCommandHandler>();
        services.AddProductsInfrastructure(configuration);

        return services;
    }
}
