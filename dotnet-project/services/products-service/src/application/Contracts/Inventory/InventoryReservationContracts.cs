namespace ProductsService.Application;

public record ReserveInventoryItemCommand(long ProductId, int Quantity);

public record ReserveInventoryCommand(
    Guid ReservationId,
    IReadOnlyList<ReserveInventoryItemCommand> Items);

public record ReservedInventoryItem(
    long ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

public record InventoryReservation(
    Guid ReservationId,
    IReadOnlyList<ReservedInventoryItem> Items);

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
