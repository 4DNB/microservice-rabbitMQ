namespace ProductsService.Application;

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
