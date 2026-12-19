using System.Security.Cryptography;
using System.Text;
using ProductsService.Domain;

namespace ProductsService.Application;

public sealed class ProductsApplicationService(IProductRepository repository) : IProductsApplicationService
{
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(ToResponse).ToList();

    public async Task<ProductResponse?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(ProductCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var product = Product.Create(
            command.Name, command.Description, command.Price, command.Stock, command.ImageUrl);
        var createdProduct = await repository.AddAsync(product, cancellationToken);
        return ToResponse(createdProduct);
    }

    public async Task<ProductResponse?> UpdateAsync(long id, ProductCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return null;

        product.UpdateDetails(
            command.Name, command.Description, command.Price, command.Stock, command.ImageUrl);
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
        ArgumentNullException.ThrowIfNull(request);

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
