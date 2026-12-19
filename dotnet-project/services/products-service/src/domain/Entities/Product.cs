namespace ProductsService.Domain;

public sealed class Product
{
    private const int MaximumNameLength = 150;
    private const int MaximumDescriptionLength = 1000;
    private const decimal MaximumPrice = 9999999999.99m;

    private Product(
        long id,
        string name,
        string? description,
        decimal price,
        int stock,
        string? imageUrl,
        DateTime createdAt,
        DateTime updatedAt)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        ImageUrl = imageUrl;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public long Id { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string? ImageUrl { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; private set; }

    public static Product Create(
        string name,
        string? description,
        decimal price,
        int stock,
        string? imageUrl)
    {
        var validName = ValidateDetails(name, description, price, stock);
        var now = DateTime.UtcNow;

        return new Product(0, validName, description, price, stock, imageUrl, now, now);
    }

    public static Product Reconstitute(
        long id,
        string name,
        string? description,
        decimal price,
        int stock,
        string? imageUrl,
        DateTime createdAt,
        DateTime updatedAt)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "A persisted product must have a positive identifier.");

        var validName = ValidateDetails(name, description, price, stock);
        return new Product(id, validName, description, price, stock, imageUrl, createdAt, updatedAt);
    }

    public void UpdateDetails(
        string name,
        string? description,
        decimal price,
        int stock,
        string? imageUrl)
    {
        var validName = ValidateDetails(name, description, price, stock);

        Name = validName;
        Description = description;
        Price = price;
        Stock = stock;
        ImageUrl = imageUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string ValidateDetails(
        string name,
        string? description,
        decimal price,
        int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name must not be empty.", nameof(name));

        var normalizedName = name.Trim();
        if (normalizedName.Length > MaximumNameLength)
            throw new ArgumentOutOfRangeException(nameof(name), $"Product name cannot exceed {MaximumNameLength} characters.");

        if (description?.Length > MaximumDescriptionLength)
            throw new ArgumentOutOfRangeException(
                nameof(description), $"Product description cannot exceed {MaximumDescriptionLength} characters.");

        if (price < 0 || price > MaximumPrice)
            throw new ArgumentOutOfRangeException(nameof(price), $"Product price must be between 0 and {MaximumPrice}.");

        if (stock < 0)
            throw new ArgumentOutOfRangeException(nameof(stock), "Product stock cannot be negative.");

        return normalizedName;
    }
}
