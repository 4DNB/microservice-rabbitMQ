using ProductsService.Domain;

namespace ProductsService.Application;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken);
    Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<Product> AddAsync(Product product, CancellationToken cancellationToken);
    Task UpdateAsync(Product product, CancellationToken cancellationToken);
    void Remove(Product product);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    Task<InventoryReservationResult> ReserveInventoryAsync(
        InventoryReservationStoreCommand command,
        CancellationToken cancellationToken);
}
