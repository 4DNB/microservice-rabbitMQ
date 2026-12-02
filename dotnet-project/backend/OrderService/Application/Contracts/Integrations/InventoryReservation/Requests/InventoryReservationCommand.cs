namespace OrderService.Application;

public record InventoryReservationItemCommand(long ProductId, int Quantity);

public record InventoryReservationCommand(
    Guid ReservationId,
    IReadOnlyList<InventoryReservationItemCommand> Items);
