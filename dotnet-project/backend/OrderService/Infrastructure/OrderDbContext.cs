using Microsoft.EntityFrameworkCore;

namespace OrderService.Infrastructure;

public sealed class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    internal DbSet<OrderRecord> Orders => Set<OrderRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderRecord>(entity =>
        {
            entity.ToTable("customer_orders");
            entity.HasKey(order => order.Id);
            entity.HasIndex(order => order.IdempotencyKey).IsUnique();
            entity.Property(order => order.RequestFingerprint).HasMaxLength(64);
            entity.Property(order => order.Status).HasMaxLength(20);
            entity.Property(order => order.Total).HasPrecision(12, 2);
            entity.HasMany(order => order.Items)
                .WithOne()
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItemRecord>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(item => item.Id);
        });
    }
}
