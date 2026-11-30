namespace OrderService.Application;

public record OrderItemCommand(long ProductId, int Quantity);

public record CreateOrderCommand(
    long UserId,
    string CustomerName,
    string CustomerEmail,
    IReadOnlyList<OrderItemCommand> Items);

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
