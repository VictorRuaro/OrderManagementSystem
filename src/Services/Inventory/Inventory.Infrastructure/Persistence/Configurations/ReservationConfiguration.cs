
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Persistence.Configurations;

public sealed class ReservationConfiguration
    : IEntityTypeConfiguration<Reservation>
{
    public void Configure(
        EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations", table =>
        {
            table.HasCheckConstraint(
                "CK_Reservations_Quantity",
                "[Quantity] > 0");

            table.HasCheckConstraint(
                "CK_Reservations_Status",
                "[Status] IN (1, 2, 3)");

            table.HasCheckConstraint(
                "CK_Reservations_Completion",
                "([Status] = 1 AND [CompletedAtUtc] IS NULL) " +
                "OR ([Status] IN (2, 3) " +
                "AND [CompletedAtUtc] IS NOT NULL)");
        });

        builder.HasKey(reservation => reservation.Id);

        builder.Property(reservation => reservation.Id)
            .ValueGeneratedNever();

        builder.Property(reservation => reservation.ProductId)
            .IsRequired();

        builder.Property(reservation => reservation.OrderId)
            .IsRequired();

        builder.Property(reservation => reservation.Quantity)
            .IsRequired();

        builder.Property(reservation => reservation.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(reservation => reservation.CreatedAtUtc)
            .IsRequired();

        builder.Property(reservation => reservation.CompletedAtUtc);

        builder.HasOne<StockItem>()
            .WithMany()
            .HasForeignKey(reservation => reservation.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(reservation => reservation.OrderId)
            .HasDatabaseName("IX_Reservations_OrderId");

        builder.HasIndex(reservation => new
        {
            reservation.ProductId,
            reservation.Status
        })
        .HasDatabaseName("IX_Reservations_ProductId_Status");

        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();
    }
}