using Microsoft.AspNetCore.Mvc;
using OrderService.Application;

namespace OrderService.Api;

[ApiController]
[Route("api/v1/orders")]
public sealed class OrdersController(ICommandHandler<CreateOrderCqrsCommand, OrderCreationResult> createOrder) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey,
        [FromBody] CreateOrderApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(
            request.UserId,
            request.CustomerName,
            request.CustomerEmail,
            request.Items.Select(item => new OrderItemCommand(item.ProductId, item.Quantity)).ToList());

        var result = await createOrder.HandleAsync(
            new CreateOrderCqrsCommand(idempotencyKey, command), cancellationToken);

        return result.Status switch
        {
            OrderCreationStatus.Created => StatusCode(201, result.Response),
            OrderCreationStatus.AlreadyConfirmed => Ok(result.Response),
            OrderCreationStatus.IdempotencyConflict or OrderCreationStatus.AlreadyRejected =>
                Conflict(new { message = result.Message }),
            OrderCreationStatus.InventoryRejected => StatusCode(
                result.InventoryFailure switch
                {
                    InventoryReservationStatus.InvalidRequest => 400,
                    InventoryReservationStatus.ProductNotFound => 404,
                    InventoryReservationStatus.InsufficientStock
                        or InventoryReservationStatus.ReservationConflict => 409,
                    _ => throw new InvalidOperationException("Rejected inventory result has no failure status.")
                },
                new { message = result.Message }),
            OrderCreationStatus.InventoryUnavailable =>
                StatusCode(503, new { message = result.Message }),
            OrderCreationStatus.ReservationMismatch =>
                StatusCode(502, new { message = result.Message }),
            _ => throw new InvalidOperationException($"Unknown order creation status: {result.Status}")
        };
    }
}
