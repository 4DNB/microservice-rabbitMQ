namespace OrderService.Application;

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
