namespace OrderService.Application;

public record OrderItemCommand(long ProductId, int Quantity);

public record CreateOrderCommand(
    long UserId,
    string CustomerName,
    string CustomerEmail,
    IReadOnlyList<OrderItemCommand> Items);

public record CreateOrderCqrsCommand(Guid IdempotencyKey, CreateOrderCommand Request);
