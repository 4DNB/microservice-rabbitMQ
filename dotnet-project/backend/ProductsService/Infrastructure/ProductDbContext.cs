using Microsoft.EntityFrameworkCore;

namespace ProductsService.Infrastructure;

public sealed class ProductDbContext(DbContextOptions<ProductDbContext> options) : DbContext(options)
{
    internal DbSet<ProductRecord> Products => Set<ProductRecord>();
    internal DbSet<InventoryReservationRecord> InventoryReservations => Set<InventoryReservationRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductRecord>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Name).HasMaxLength(150).IsRequired();
            entity.Property(product => product.Description).HasMaxLength(1000);
            entity.Property(product => product.Price).HasPrecision(12, 2);
        });

        modelBuilder.Entity<InventoryReservationRecord>(entity =>
        {
            entity.ToTable("inventory_reservations");
            entity.HasKey(reservation => reservation.ReservationId);
            entity.Property(reservation => reservation.ReservationId).HasColumnName("reservation_id");
            entity.Property(reservation => reservation.RequestFingerprint)
                .HasColumnName("request_fingerprint")
                .HasMaxLength(64)
                .IsRequired();
            entity.Property(reservation => reservation.ResponseJson)
                .HasColumnName("response_json")
                .HasColumnType("jsonb");
            entity.Property(reservation => reservation.CreatedAt).HasColumnName("created_at");
        });
    }
}
