using System.Security.Cryptography;
using System.Text;

namespace OrderService.Application;

public static class OrderRequestFingerprint
{
    public static string Create(CreateOrderCommand request)
    {
        var items = request.Items.OrderBy(item => item.ProductId).ThenBy(item => item.Quantity)
            .Select(item => $"{item.ProductId}:{item.Quantity}");
        var text = $"{request.UserId}\n{request.CustomerName.Length}:{request.CustomerName}\n" +
            $"{request.CustomerEmail.Length}:{request.CustomerEmail}\n{string.Join(",", items)}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    }
}
