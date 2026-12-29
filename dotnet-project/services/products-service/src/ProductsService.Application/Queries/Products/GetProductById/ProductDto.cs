using ProductsService.Domain;

namespace ProductsService.Application;

public record ProductDto(
    long Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string? ImageUrl,
    DateTime CreatedAt,
    DateTime UpdatedAt);

internal static class ProductMappings
{
    public static ProductDto ToDto(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price, product.Stock,
            product.ImageUrl, product.CreatedAt, product.UpdatedAt);
}
