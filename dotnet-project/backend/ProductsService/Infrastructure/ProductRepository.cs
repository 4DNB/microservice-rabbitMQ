using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProductsService.Application;
using ProductsService.Domain;

namespace ProductsService.Infrastructure;

internal sealed class ProductRepository(ProductDbContext dbContext) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken) =>
        (await dbContext.Products.AsNoTracking().ToListAsync(cancellationToken))
            .Select(ToDomain)
            .ToList();

    public async Task<Product?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.AsNoTracking()
            .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
        return product is null ? null : ToDomain(product);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        var record = ToRecord(product);
        await dbContext.Products.AddAsync(record, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        product.Id = record.Id;
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken)
    {
        dbContext.Products.Update(ToRecord(product));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public void Remove(Product product) => dbContext.Products.Remove(ToRecord(product));

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task<InventoryReservationResult> ReserveInventoryAsync(
        InventoryReservationStoreCommand command,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var reservationInserted = await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO inventory_reservations
                (reservation_id, request_fingerprint, response_json, created_at)
            VALUES
                ({command.ReservationId}, {command.RequestFingerprint}, NULL, {DateTime.UtcNow})
            ON CONFLICT (reservation_id) DO NOTHING
            """,
            cancellationToken);

        if (reservationInserted == 0)
        {
            var existing = await dbContext.InventoryReservations
                .AsNoTracking()
                .SingleAsync(
                    reservation => reservation.ReservationId == command.ReservationId,
                    cancellationToken);
            if (existing.RequestFingerprint != command.RequestFingerprint)
            {
                await transaction.CommitAsync(cancellationToken);
                return new InventoryReservationResult(InventoryReservationStatus.ReservationConflict);
            }

            var storedResponse = existing.ResponseJson
                ?? throw new InvalidOperationException("A committed inventory reservation has no response.");
            var storedReservation = JsonSerializer.Deserialize<StoredInventoryReservation>(storedResponse)
                ?? throw new InvalidOperationException("A stored inventory reservation response is invalid.");
            await transaction.CommitAsync(cancellationToken);
            return new InventoryReservationResult(
                InventoryReservationStatus.Success,
                ToDomain(storedReservation));
        }

        var reservationItems = new List<ReservedInventoryItem>();
        foreach (var item in command.Items)
        {
            var product = await dbContext.Products.AsNoTracking()
                .Where(product => product.Id == item.ProductId)
                .Select(product => new { product.Id, product.Name, product.Price })
                .SingleOrDefaultAsync(cancellationToken);
            if (product is null)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new InventoryReservationResult(InventoryReservationStatus.ProductNotFound);
            }

            var updatedRows = await dbContext.Products
                .Where(product => product.Id == item.ProductId && product.Stock >= item.Quantity)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(product => product.Stock, product => product.Stock - item.Quantity)
                        .SetProperty(product => product.UpdatedAt, DateTime.UtcNow),
                    cancellationToken);
            if (updatedRows == 0)
            {
                var productStillExists = await dbContext.Products
                    .AnyAsync(product => product.Id == item.ProductId, cancellationToken);
                await transaction.RollbackAsync(cancellationToken);
                return new InventoryReservationResult(
                    productStillExists
                        ? InventoryReservationStatus.InsufficientStock
                        : InventoryReservationStatus.ProductNotFound);
            }

            reservationItems.Add(new ReservedInventoryItem(
                product.Id, product.Name, item.Quantity, product.Price));
        }

        var reservation = new InventoryReservation(command.ReservationId, reservationItems);
        var reservationRecord = await dbContext.InventoryReservations.SingleAsync(
            item => item.ReservationId == command.ReservationId,
            cancellationToken);
        reservationRecord.ResponseJson = JsonSerializer.Serialize(ToStored(reservation));
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new InventoryReservationResult(InventoryReservationStatus.Success, reservation);
    }

    private static Product ToDomain(ProductRecord record) =>
        new()
        {
            Id = record.Id,
            Name = record.Name,
            Description = record.Description,
            Price = record.Price,
            Stock = record.Stock,
            ImageUrl = record.ImageUrl,
            CreatedAt = record.CreatedAt,
            UpdatedAt = record.UpdatedAt
        };

    private static ProductRecord ToRecord(Product product) =>
        new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };

    private static InventoryReservation ToDomain(StoredInventoryReservation stored) =>
        new(
            stored.ReservationId,
            stored.Items.Select(item =>
                new ReservedInventoryItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice))
                .ToList());

    private static StoredInventoryReservation ToStored(InventoryReservation reservation) =>
        new(
            reservation.ReservationId,
            reservation.Items.Select(item =>
                new StoredInventoryItem(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice))
                .ToList());

    private sealed record StoredInventoryReservation(
        Guid ReservationId,
        List<StoredInventoryItem> Items);

    private sealed record StoredInventoryItem(
        long ProductId,
        string ProductName,
        int Quantity,
        decimal UnitPrice);
}
