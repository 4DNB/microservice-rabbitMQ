using System.Security.Cryptography;
using System.Text;
using ProductsService.Domain;

namespace ProductsService.Application;

public record ProductCommand(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string? ImageUrl);

public record ReserveInventoryItemCommand(long ProductId, int Quantity);
public record ReserveInventoryCommand(Guid ReservationId, IReadOnlyList<ReserveInventoryItemCommand> Items);

public record ReservedInventoryItem(long ProductId, string ProductName, int Quantity, decimal UnitPrice);
public record InventoryReservation(Guid ReservationId, IReadOnlyList<ReservedInventoryItem> Items);

public record ProductResponse(
    long Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string? ImageUrl,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public enum InventoryReservationStatus
{
    Success,
    ProductNotFound,
    InsufficientStock,
    ReservationConflict,
    InvalidRequest
}

public record InventoryReservationResult(
    InventoryReservationStatus Status,
    InventoryReservation? Reservation = null);

public record InventoryReservationStoreCommand(
    Guid ReservationId,
    string RequestFingerprint,
    IReadOnlyList<ReserveInventoryItemCommand> Items);

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken);
    Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task AddAsync(Product product, CancellationToken cancellationToken);
    Task UpdateAsync(Product product, CancellationToken cancellationToken);
    void Remove(Product product);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    Task<InventoryReservationResult> ReserveInventoryAsync(
        InventoryReservationStoreCommand command,
        CancellationToken cancellationToken);
}

public interface IProductsApplicationService
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProductResponse?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<ProductResponse> CreateAsync(ProductCommand command, CancellationToken cancellationToken);
    Task<ProductResponse?> UpdateAsync(long id, ProductCommand command, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
    Task<InventoryReservationResult> ReserveInventoryAsync(
        ReserveInventoryCommand command,
        CancellationToken cancellationToken);
}

public sealed class ProductsApplicationService(IProductRepository repository) : IProductsApplicationService
{
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(ToResponse).ToList();

    public async Task<ProductResponse?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(ProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            ImageUrl = request.ImageUrl
        };
        await repository.AddAsync(product, cancellationToken);
        return ToResponse(product);
    }

    public async Task<ProductResponse?> UpdateAsync(long id, ProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return null;

        product.Name = request.Name.Trim();
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.ImageUrl = request.ImageUrl;
        product.UpdatedAt = DateTime.UtcNow;
        await repository.UpdateAsync(product, cancellationToken);
        return ToResponse(product);
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return false;

        repository.Remove(product);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<InventoryReservationResult> ReserveInventoryAsync(
        ReserveInventoryCommand request,
        CancellationToken cancellationToken)
    {
        if (request.ReservationId == Guid.Empty
            || request.Items is null
            || request.Items.Count == 0
            || request.Items.Any(item =>
                item is null || item.ProductId <= 0 || item.Quantity <= 0))
        {
            return Task.FromResult(new InventoryReservationResult(InventoryReservationStatus.InvalidRequest));
        }

        var canonicalItems = request.Items
            .OrderBy(item => item.ProductId)
            .ThenBy(item => item.Quantity)
            .ToList();
        var fingerprintInput = string.Join(
            "\n",
            canonicalItems.Select(item => $"{item.ProductId}:{item.Quantity}"));
        var fingerprint = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(fingerprintInput))).ToLowerInvariant();

        return repository.ReserveInventoryAsync(
            new InventoryReservationStoreCommand(request.ReservationId, fingerprint, canonicalItems),
            cancellationToken);
    }

    private static ProductResponse ToResponse(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price, product.Stock,
            product.ImageUrl, product.CreatedAt, product.UpdatedAt);
}
