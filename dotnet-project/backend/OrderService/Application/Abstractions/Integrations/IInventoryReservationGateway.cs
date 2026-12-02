namespace OrderService.Application;

public interface IInventoryReservationGateway
{
    Task<InventoryReservationOutcome> ReserveAsync(
        InventoryReservationCommand request,
        CancellationToken cancellationToken);
}
