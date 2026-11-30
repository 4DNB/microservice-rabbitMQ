namespace OrderService.Infrastructure;

internal sealed class OrderRecord
{
    public Guid Id { get; set; }
    public Guid IdempotencyKey { get; set; }
    public string RequestFingerprint { get; set; } = "";
    public long UserId { get; set; }
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItemRecord> Items { get; set; } = [];
}

internal sealed class OrderItemRecord
{
    public long Id { get; set; }
    public Guid OrderId { get; set; }
    public long ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
