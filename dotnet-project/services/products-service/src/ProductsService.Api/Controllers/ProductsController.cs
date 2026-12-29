using Microsoft.AspNetCore.Mvc;
using ProductsService.Application;

namespace ProductsService.Api;

[ApiController]
[Route("api/v1/products")]
public sealed class ProductsController(
    IQueryHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>> getProducts,
    IQueryHandler<GetProductByIdQuery, ProductDto?> getProduct,
    ICommandHandler<CreateProductCommand, ProductDto> createProduct,
    ICommandHandler<UpdateProductCommand, ProductDto?> updateProduct,
    ICommandHandler<DeleteProductCommand, bool> deleteProduct) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<ProductDto>> GetAll(CancellationToken cancellationToken) =>
        await getProducts.HandleAsync(new GetAllProductsQuery(), cancellationToken);

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProductDto>> Get(long id, CancellationToken cancellationToken)
    {
        var product = await getProduct.HandleAsync(new GetProductByIdQuery(id), cancellationToken);
        return product is null
            ? NotFound(new { message = "Producto no encontrado" })
            : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] ProductApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ProductCommand(
            request.Name, request.Description, request.Price, request.Stock, request.ImageUrl);
        var product = await createProduct.HandleAsync(new CreateProductCommand(command), cancellationToken);
        return Created($"/api/v1/products/{product.Id}", product);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ProductDto>> Update(
        long id,
        [FromBody] ProductApiRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ProductCommand(
            request.Name, request.Description, request.Price, request.Stock, request.ImageUrl);
        var product = await updateProduct.HandleAsync(new UpdateProductCommand(id, command), cancellationToken);
        return product is null
            ? NotFound(new { message = "Producto no encontrado" })
            : Ok(product);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken) =>
        await deleteProduct.HandleAsync(new DeleteProductCommand(id), cancellationToken)
            ? NoContent()
            : NotFound(new { message = "Producto no encontrado" });

}

[ApiController]
[Route("internal/v1/inventory/reservations")]
public sealed class InventoryController(
    ICommandHandler<ReserveInventoryCommand, InventoryReservationResult> reserveInventory,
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
        var result = await reserveInventory.HandleAsync(command, cancellationToken);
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
