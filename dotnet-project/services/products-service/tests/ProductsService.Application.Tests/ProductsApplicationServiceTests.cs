using ProductsService.Application;
using ProductsService.Domain;
using Xunit;

namespace ProductsService.Application.Tests;

public sealed class ProductsApplicationServiceTests
{
    [Fact]
    public async Task ReserveInventory_RejectsInvalidQuantityWithoutCallingRepository()
    {
        var repository = new FakeProductRepository();
        var service = new ProductsApplicationService(repository);

        var result = await service.ReserveInventoryAsync(
            new ReserveInventoryCommand(
                Guid.NewGuid(),
                [new ReserveInventoryItemCommand(42, -1)]),
            CancellationToken.None);

        Assert.Equal(InventoryReservationStatus.InvalidRequest, result.Status);
        Assert.Null(repository.LastReservationCommand);
    }

    [Fact]
    public async Task ReserveInventory_RejectsNullItemWithoutCallingRepository()
    {
        var repository = new FakeProductRepository();
        var service = new ProductsApplicationService(repository);

        var result = await service.ReserveInventoryAsync(
            new ReserveInventoryCommand(Guid.NewGuid(), [null!]),
            CancellationToken.None);

        Assert.Equal(InventoryReservationStatus.InvalidRequest, result.Status);
        Assert.Null(repository.LastReservationCommand);
    }

    [Fact]
    public async Task ReserveInventory_RejectsEmptyReservationId()
    {
        var repository = new FakeProductRepository();
        var service = new ProductsApplicationService(repository);

        var result = await service.ReserveInventoryAsync(
            new ReserveInventoryCommand(Guid.Empty, [new ReserveInventoryItemCommand(42, 1)]),
            CancellationToken.None);

        Assert.Equal(InventoryReservationStatus.InvalidRequest, result.Status);
        Assert.Null(repository.LastReservationCommand);
    }

    [Fact]
    public async Task ReserveInventory_UsesStableFingerprintForReorderedItems()
    {
        var repository = new FakeProductRepository();
        var service = new ProductsApplicationService(repository);
        var reservationId = Guid.NewGuid();

        await service.ReserveInventoryAsync(
            new ReserveInventoryCommand(
                reservationId,
                [
                    new ReserveInventoryItemCommand(20, 2),
                    new ReserveInventoryItemCommand(10, 1)
                ]),
            CancellationToken.None);
        var firstFingerprint = repository.LastReservationCommand?.RequestFingerprint;

        await service.ReserveInventoryAsync(
            new ReserveInventoryCommand(
                reservationId,
                [
                    new ReserveInventoryItemCommand(10, 1),
                    new ReserveInventoryItemCommand(20, 2)
                ]),
            CancellationToken.None);

        Assert.NotNull(firstFingerprint);
        Assert.Equal(firstFingerprint, repository.LastReservationCommand?.RequestFingerprint);
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        public InventoryReservationStoreCommand? LastReservationCommand { get; private set; }

        public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Product>>([]);

        public Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken) =>
            Task.FromResult<Product?>(null);

        public Task<Product> AddAsync(Product product, CancellationToken cancellationToken) =>
            Task.FromResult(product);

        public Task UpdateAsync(Product product, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public void Remove(Product product)
        {
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<InventoryReservationResult> ReserveInventoryAsync(
            InventoryReservationStoreCommand command,
            CancellationToken cancellationToken)
        {
            LastReservationCommand = command;
            return Task.FromResult(
                new InventoryReservationResult(InventoryReservationStatus.Success));
        }
    }
}
