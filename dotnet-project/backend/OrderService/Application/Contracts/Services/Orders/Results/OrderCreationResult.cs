namespace OrderService.Application;

public enum OrderCreationStatus
{
    Created,
    AlreadyConfirmed,
    IdempotencyConflict,
    AlreadyRejected,
    InventoryRejected,
    InventoryUnavailable,
    ReservationMismatch
}

public record OrderCreationResult(
    OrderCreationStatus Status,
    string? Message = null,
    OrderResponse? Response = null,
    InventoryReservationStatus? InventoryFailure = null);
