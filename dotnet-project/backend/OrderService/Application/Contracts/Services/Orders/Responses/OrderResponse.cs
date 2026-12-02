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
