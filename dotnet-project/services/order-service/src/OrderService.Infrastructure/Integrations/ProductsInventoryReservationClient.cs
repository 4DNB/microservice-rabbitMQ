using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using OrderService.Application;

namespace OrderService.Infrastructure;

internal sealed class ProductsInventoryReservationGateway(
    HttpClient httpClient,
    IConfiguration configuration) : IInventoryReservationGateway
{
    public async Task<InventoryReservationOutcome> ReserveAsync(
        InventoryReservationCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, "/internal/v1/inventory/reservations")
            {
                Content = JsonContent.Create(new InventoryReservationApiRequest(
                    request.ReservationId,
                    request.Items.Select(item =>
                        new InventoryReservationApiItem(item.ProductId, item.Quantity)).ToList()))
            };
            message.Headers.TryAddWithoutValidation(
                "X-Inventory-Service-Key",
                configuration["INVENTORY_SERVICE_API_KEY"] ?? "");

            using var response = await httpClient.SendAsync(message, cancellationToken);
            var status = response.StatusCode switch
            {
                HttpStatusCode.BadRequest => InventoryReservationStatus.InvalidRequest,
                HttpStatusCode.NotFound => InventoryReservationStatus.ProductNotFound,
                HttpStatusCode.Conflict => await MapConflictAsync(response, cancellationToken),
                _ when response.IsSuccessStatusCode => InventoryReservationStatus.Success,
                _ => InventoryReservationStatus.Unavailable
            };
            var reservation = response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<InventoryReservationApiResponse>(
                    cancellationToken: cancellationToken)
                : null;
            return new InventoryReservationOutcome(
                status,
                reservation is null
                    ? null
                    : new InventoryReservation(
                        reservation.ReservationId,
                        reservation.Items.Select(item => new ReservedInventoryItem(
                            item.ProductId, item.ProductName, item.Quantity, item.UnitPrice)).ToList()));
        }
        catch (HttpRequestException)
        {
            return new InventoryReservationOutcome(InventoryReservationStatus.Unavailable, null);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new InventoryReservationOutcome(InventoryReservationStatus.Unavailable, null);
        }
    }

    private static async Task<InventoryReservationStatus> MapConflictAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var error = await response.Content.ReadFromJsonAsync<InventoryReservationApiError>(
            cancellationToken: cancellationToken);
        return error?.Code switch
        {
            "insufficient_stock" => InventoryReservationStatus.InsufficientStock,
            "reservation_conflict" => InventoryReservationStatus.ReservationConflict,
            _ => throw new InvalidDataException("Products returned an unknown inventory conflict.")
        };
    }

    private sealed record InventoryReservationApiRequest(
        Guid ReservationId,
        List<InventoryReservationApiItem> Items);

    private sealed record InventoryReservationApiItem(long ProductId, int Quantity);

    private sealed record InventoryReservationApiResponse(
        Guid ReservationId,
        List<InventoryReservationApiItemResponse> Items);

    private sealed record InventoryReservationApiItemResponse(
        long ProductId,
        string ProductName,
        int Quantity,
        decimal UnitPrice);

    private sealed record InventoryReservationApiError(string Code, string Message);
}
