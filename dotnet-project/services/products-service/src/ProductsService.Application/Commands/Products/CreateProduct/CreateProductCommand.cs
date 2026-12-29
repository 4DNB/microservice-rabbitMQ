namespace ProductsService.Application;

public record ProductCommand(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string? ImageUrl);

public record CreateProductCommand(ProductCommand Command);
