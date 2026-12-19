namespace ProductsService.Application;

public record ProductCommand(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string? ImageUrl);

public record ProductResponse(
    long Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string? ImageUrl,
    DateTime CreatedAt,
    DateTime UpdatedAt);
