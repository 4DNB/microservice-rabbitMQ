using OrderService.Domain;

namespace OrderService.Application;

public sealed class OrderApplicationService(
    IOrderRepository orders,
    IInventoryReservationGateway inventory) : IOrderApplicationService
{
    public async Task<OrderCreationResult> CreateAsync(
        Guid idempotencyKey,
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var requestFingerprint = OrderRequestFingerprint.Create(request);
        var existing = await orders.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        if (existing is not null)
            return await HandleExistingAsync(existing, requestFingerprint, request, cancellationToken);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            IdempotencyKey = idempotencyKey,
            RequestFingerprint = requestFingerprint,
            UserId = request.UserId,
            CustomerName = request.CustomerName.Trim(),
            CustomerEmail = request.CustomerEmail.Trim().ToLowerInvariant(),
            Status = OrderStatus.PENDING
        };
        var registration = await orders.RegisterAsync(order, cancellationToken);
        if (!registration.Created)
            return await HandleExistingAsync(registration.Order, requestFingerprint, request, cancellationToken);

        return await ConfirmAsync(registration.Order, request, cancellationToken);
    }

    private async Task<OrderCreationResult> HandleExistingAsync(
        Order existing,
        string requestFingerprint,
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        if (existing.RequestFingerprint != requestFingerprint)
            return new OrderCreationResult(
                OrderCreationStatus.IdempotencyConflict,
                "La clave de idempotencia ya se usó con otra solicitud");
        if (existing.Status == OrderStatus.CONFIRMED)
            return new OrderCreationResult(
                OrderCreationStatus.AlreadyConfirmed,
                Response: ToResponse(existing));
        if (existing.Status == OrderStatus.REJECTED)
            return new OrderCreationResult(OrderCreationStatus.AlreadyRejected, "El pedido ya fue rechazado");

        return await ConfirmAsync(existing, request, cancellationToken);
    }

    private async Task<OrderCreationResult> ConfirmAsync(
        Order order,
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var reservation = await inventory.ReserveAsync(
            new InventoryReservationCommand(
                order.Id,
                request.Items.Select(item =>
                    new InventoryReservationItemCommand(item.ProductId, item.Quantity)).ToList()),
            cancellationToken);

        if (reservation.Status is InventoryReservationStatus.InvalidRequest
            or InventoryReservationStatus.ProductNotFound
            or InventoryReservationStatus.InsufficientStock
            or InventoryReservationStatus.ReservationConflict)
        {
            order.Status = OrderStatus.REJECTED;
            await orders.SaveAsync(order, cancellationToken);
            return new OrderCreationResult(
                OrderCreationStatus.InventoryRejected,
                "No se pudo reservar el inventario para este pedido",
                InventoryFailure: reservation.Status);
        }

        if (reservation.Status != InventoryReservationStatus.Success)
        {
            await orders.SaveAsync(order, cancellationToken);
            return new OrderCreationResult(
                OrderCreationStatus.InventoryUnavailable,
                "El pedido está pendiente; inténtalo de nuevo más tarde");
        }

        var inventoryReservation = reservation.Reservation;
        if (inventoryReservation is null || inventoryReservation.ReservationId != order.Id)
            return new OrderCreationResult(
                OrderCreationStatus.ReservationMismatch,
                "La reserva de inventario no coincide con el pedido");

        order.Items = inventoryReservation.Items.Select(item => new OrderItemSnapshot
        {
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        }).ToList();
        order.Total = order.Items.Sum(item => item.UnitPrice * item.Quantity);
        order.Status = OrderStatus.CONFIRMED;
        await orders.SaveAsync(order, cancellationToken);
        return new OrderCreationResult(
            OrderCreationStatus.Created,
            Response: ToResponse(order));
    }

    private static OrderResponse ToResponse(Order order) =>
        new(order.Id, order.UserId, order.CustomerName, order.CustomerEmail, order.Status.ToString(),
            order.Total, order.CreatedAt,
            order.Items.Select(item =>
                new OrderItemResponse(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice)).ToList());
}
