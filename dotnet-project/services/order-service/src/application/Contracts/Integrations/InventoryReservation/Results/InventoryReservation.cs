namespace OrderService.Application;

public record ReservedInventoryItem(long ProductId, string ProductName, int Quantity, decimal UnitPrice);

public record InventoryReservation(Guid ReservationId, IReadOnlyList<ReservedInventoryItem> Items);
