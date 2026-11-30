using OrderService.Domain;

namespace OrderService.Application;

public interface IOrderRepository
{
    Task<Order?> GetByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken);
    Task<OrderRegistrationResult> RegisterAsync(Order order, CancellationToken cancellationToken);
    Task SaveAsync(Order order, CancellationToken cancellationToken);
}

public record OrderRegistrationResult(bool Created, Order Order);

public interface IInventoryReservationGateway
{
    Task<InventoryReservationOutcome> ReserveAsync(
        InventoryReservationCommand request,
        CancellationToken cancellationToken);
}

public interface IOrderApplicationService
{
    Task<OrderCreationResult> CreateAsync(
        Guid idempotencyKey,
        CreateOrderCommand request,
        CancellationToken cancellationToken);
}

