namespace OrderService.Application;

public record OrderItemResponse(long ProductId, string ProductName, int Quantity, decimal UnitPrice);

public record OrderResponse(
    Guid Id,
    long UserId,
    string CustomerName,
    string CustomerEmail,
    string Status,
    decimal Total,
    DateTime CreatedAt,
    List<OrderItemResponse> Items);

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
