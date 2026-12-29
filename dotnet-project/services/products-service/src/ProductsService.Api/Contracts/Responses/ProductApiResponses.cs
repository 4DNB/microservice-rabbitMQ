namespace ProductsService.Api;

public record ReservationItemApiResponse(long ProductId, string ProductName, int Quantity, decimal UnitPrice);
public record ReservationApiResponse(Guid ReservationId, List<ReservationItemApiResponse> Items);
public record InventoryReservationApiError(string Code, string Message);
