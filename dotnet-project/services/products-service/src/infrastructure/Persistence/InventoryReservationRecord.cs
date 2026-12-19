namespace ProductsService.Infrastructure;

internal sealed class InventoryReservationRecord
{
    public Guid ReservationId { get; set; }
    public string RequestFingerprint { get; set; } = "";
    public string? ResponseJson { get; set; }
    public DateTime CreatedAt { get; set; }
}
