using System.ComponentModel.DataAnnotations;

namespace OrderService.Api;

public record OrderItemApiRequest(
    [property: Range(1, long.MaxValue)] long ProductId,
    [property: Range(1, int.MaxValue)] int Quantity);

public record CreateOrderApiRequest(
    [property: Range(1, long.MaxValue)] long UserId,
    [property: Required, MaxLength(100)] string CustomerName,
    [property: Required, EmailAddress, MaxLength(254)] string CustomerEmail,
    [property: Required, MinLength(1)] List<OrderItemApiRequest> Items);
