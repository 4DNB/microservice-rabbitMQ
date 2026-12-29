using System.Security.Cryptography;
using System.Text;

namespace ProductsService.Application;

public sealed class ReserveInventoryCommandHandler(IProductRepository repository) : ICommandHandler<ReserveInventoryCommand, InventoryReservationResult>
{
    public Task<InventoryReservationResult> HandleAsync(ReserveInventoryCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (command.ReservationId == Guid.Empty || command.Items is null || command.Items.Count == 0 ||
            command.Items.Any(item => item is null || item.ProductId <= 0 || item.Quantity <= 0))
            return Task.FromResult(new InventoryReservationResult(InventoryReservationStatus.InvalidRequest));
        var canonicalItems = command.Items.OrderBy(item => item.ProductId).ThenBy(item => item.Quantity).ToList();
        var fingerprintInput = string.Join("\n", canonicalItems.Select(item => $"{item.ProductId}:{item.Quantity}"));
        var fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fingerprintInput))).ToLowerInvariant();
        return repository.ReserveInventoryAsync(
            new InventoryReservationStoreCommand(command.ReservationId, fingerprint, canonicalItems), cancellationToken);
    }
}
