using System.ComponentModel.DataAnnotations;

namespace ProductsService.Api;

public record ProductApiRequest(
    [property: Required, MinLength(2), MaxLength(150)] string Name,
    [property: MaxLength(1000)] string? Description,
    [property: Range(0, 9999999999.99)] decimal Price,
    [property: Range(0, int.MaxValue)] int Stock,
    [property: MaxLength(4000000)] string? ImageUrl);

public record ReserveInventoryItemApiRequest(
    [property: Range(1, long.MaxValue)] long ProductId,
    [property: Range(1, int.MaxValue)] int Quantity);

public record ReserveInventoryApiRequest(
    Guid ReservationId,
    [property: Required, MinLength(1)] List<ReserveInventoryItemApiRequest> Items) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReservationId == Guid.Empty)
            yield return new ValidationResult("ReservationId must not be empty.", [nameof(ReservationId)]);
    }
}

public record ReservationItemApiResponse(long ProductId, string ProductName, int Quantity, decimal UnitPrice);
public record ReservationApiResponse(Guid ReservationId, List<ReservationItemApiResponse> Items);
public record InventoryReservationApiError(string Code, string Message);
