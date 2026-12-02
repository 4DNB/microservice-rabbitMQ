namespace OrderService.Application;

public interface IOrderApplicationService
{
    Task<OrderCreationResult> CreateAsync(
        Guid idempotencyKey,
        CreateOrderCommand request,
        CancellationToken cancellationToken);
}
