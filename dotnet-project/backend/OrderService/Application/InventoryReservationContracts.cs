namespace OrderService.Application;

public record InventoryReservationItemCommand(long ProductId, int Quantity);
public record InventoryReservationCommand(
    Guid ReservationId,
    IReadOnlyList<InventoryReservationItemCommand> Items);
public record ReservedInventoryItem(long ProductId, string ProductName, int Quantity, decimal UnitPrice);
public record InventoryReservation(Guid ReservationId, IReadOnlyList<ReservedInventoryItem> Items);

public enum InventoryReservationStatus
{
    Success,
    InvalidRequest,
    ProductNotFound,
    InsufficientStock,
    ReservationConflict,
    Unavailable
}

public record InventoryReservationOutcome(
    InventoryReservationStatus Status,
    InventoryReservation? Reservation);
