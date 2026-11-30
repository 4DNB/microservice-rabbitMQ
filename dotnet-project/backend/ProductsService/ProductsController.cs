using Microsoft.AspNetCore.Mvc;
using ProductsService.Application;

namespace ProductsService.Api;

[ApiController]
[Route("api/v1/products")]
public sealed class ProductsController(IProductsApplicationService products) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<ProductResponse>> GetAll(CancellationToken cancellationToken) =>
        await products.GetAllAsync(cancellationToken);

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProductResponse>> Get(long id, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(id, cancellationToken);
        return product is null
            ? NotFound(new { message = "Producto no encontrado" })
            : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(
        [FromBody] ProductApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ProductCommand(
            request.Name, request.Description, request.Price, request.Stock, request.ImageUrl);
        var product = await products.CreateAsync(command, cancellationToken);
        return Created($"/api/v1/products/{product.Id}", product);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ProductResponse>> Update(
        long id,
        [FromBody] ProductApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ProductCommand(
            request.Name, request.Description, request.Price, request.Stock, request.ImageUrl);
        var product = await products.UpdateAsync(id, command, cancellationToken);
        return product is null
            ? NotFound(new { message = "Producto no encontrado" })
            : Ok(product);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken) =>
        await products.DeleteAsync(id, cancellationToken)
            ? NoContent()
            : NotFound(new { message = "Producto no encontrado" });

}

[ApiController]
[Route("internal/v1/inventory/reservations")]
public sealed class InventoryController(
    IProductsApplicationService products,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ReservationApiResponse>> Reserve(
        [FromHeader(Name = "X-Inventory-Service-Key")] string? apiKey,
        [FromBody] ReserveInventoryApiRequest request,
        CancellationToken cancellationToken)
    {
        var configuredKey = configuration["INVENTORY_SERVICE_API_KEY"];
        if (string.IsNullOrWhiteSpace(configuredKey))
            return StatusCode(503, new { message = "Inventory service key is not configured" });
        if (!FixedTimeEquals(configuredKey, apiKey))
            return Unauthorized(new { message = "Invalid inventory service key" });

        var command = new ReserveInventoryCommand(
            request.ReservationId,
            request.Items.Select(item =>
                new ReserveInventoryItemCommand(item.ProductId, item.Quantity)).ToList());
        var result = await products.ReserveInventoryAsync(command, cancellationToken);
        return result.Status switch
        {
            InventoryReservationStatus.Success => Ok(ToResponse(result.Reservation)),
            InventoryReservationStatus.ProductNotFound => NotFound(new { message = "Producto no encontrado" }),
            InventoryReservationStatus.InsufficientStock => Conflict(
                new InventoryReservationApiError("insufficient_stock", "Inventario insuficiente")),
            InventoryReservationStatus.ReservationConflict => Conflict(
                new InventoryReservationApiError("reservation_conflict", "La reserva ya existe con otros artículos")),
            InventoryReservationStatus.InvalidRequest => BadRequest(new { message = "La solicitud de reserva no es válida" }),
            _ => throw new InvalidOperationException($"Unknown reservation status: {result.Status}")
        };
    }

    private static ReservationApiResponse ToResponse(InventoryReservation? reservation)
    {
        var value = reservation
            ?? throw new InvalidOperationException("Successful inventory reservation has no result.");
        return new ReservationApiResponse(
            value.ReservationId,
            value.Items.Select(item => new ReservationItemApiResponse(
                item.ProductId, item.ProductName, item.Quantity, item.UnitPrice)).ToList());
    }

    private static bool FixedTimeEquals(string expected, string? provided)
    {
        if (provided is null || expected.Length != provided.Length)
            return false;

        var difference = 0;
        for (var index = 0; index < expected.Length; index++)
            difference |= expected[index] ^ provided[index];
        return difference == 0;
    }
}
