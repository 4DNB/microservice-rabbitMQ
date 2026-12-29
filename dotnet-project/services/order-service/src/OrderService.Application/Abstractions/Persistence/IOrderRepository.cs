using OrderService.Domain;

namespace OrderService.Application;

public interface IOrderRepository
{
    Task<Order?> GetByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken);
    Task<OrderRegistrationResult> RegisterAsync(Order order, CancellationToken cancellationToken);
    Task SaveAsync(Order order, CancellationToken cancellationToken);
}
