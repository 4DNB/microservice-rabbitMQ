using Microsoft.EntityFrameworkCore;
using Npgsql;
using OrderService.Application;
using OrderService.Domain;

namespace OrderService.Infrastructure;

internal sealed class OrderRepository(OrderDbContext dbContext) : IOrderRepository
{
    public Task<Order?> GetByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken) =>
        FindOrderAsync(idempotencyKey, cancellationToken);

    private async Task<Order?> FindOrderAsync(Guid idempotencyKey, CancellationToken cancellationToken)
    {
        var record = await dbContext.Orders.Include(order => order.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(order => order.IdempotencyKey == idempotencyKey, cancellationToken);
        return record is null ? null : ToDomain(record);
    }

    public async Task<OrderRegistrationResult> RegisterAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        var record = ToRecord(order);
        await dbContext.Orders.AddAsync(record, cancellationToken);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return new OrderRegistrationResult(true, order);
        }
        catch (DbUpdateException exception) when (
            exception.GetBaseException() is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            dbContext.Entry(record).State = EntityState.Detached;
            var existing = await GetByIdempotencyKeyAsync(order.IdempotencyKey, cancellationToken);
            if (existing is null)
                throw;

            return new OrderRegistrationResult(false, existing);
        }
    }

    public async Task SaveAsync(Order order, CancellationToken cancellationToken)
    {
        var record = await dbContext.Orders.Include(existing => existing.Items)
            .SingleAsync(existing => existing.Id == order.Id, cancellationToken);
        record.RequestFingerprint = order.RequestFingerprint;
        record.UserId = order.UserId;
        record.CustomerName = order.CustomerName;
        record.CustomerEmail = order.CustomerEmail;
        record.Status = order.Status.ToString();
        record.Total = order.Total;
        record.Items.Clear();
        record.Items.AddRange(order.Items.Select(item => new OrderItemRecord
        {
            OrderId = order.Id,
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        }));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Order ToDomain(OrderRecord record) =>
        new()
        {
            Id = record.Id,
            IdempotencyKey = record.IdempotencyKey,
            RequestFingerprint = record.RequestFingerprint,
            UserId = record.UserId,
            CustomerName = record.CustomerName,
            CustomerEmail = record.CustomerEmail,
            Status = Enum.Parse<OrderStatus>(record.Status),
            Total = record.Total,
            CreatedAt = record.CreatedAt,
            Items = record.Items.Select(item => new OrderItemSnapshot
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };

    private static OrderRecord ToRecord(Order order) =>
        new()
        {
            Id = order.Id,
            IdempotencyKey = order.IdempotencyKey,
            RequestFingerprint = order.RequestFingerprint,
            UserId = order.UserId,
            CustomerName = order.CustomerName,
            CustomerEmail = order.CustomerEmail,
            Status = order.Status.ToString(),
            Total = order.Total,
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(item => new OrderItemRecord
            {
                OrderId = order.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };
}
