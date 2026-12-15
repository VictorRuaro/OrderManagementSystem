
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Persistence.Configurations;

public sealed class StockItemConfiguration
    : IEntityTypeConfiguration<StockItem>
{
    public void Configure(
        EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("StockItems", table =>
        {
            table.HasCheckConstraint(
                "CK_StockItems_OnHandQuantity",
                "[OnHandQuantity] >= 0");

            table.HasCheckConstraint(
                "CK_StockItems_ReservedQuantity",
                "[ReservedQuantity] >= 0");

            table.HasCheckConstraint(
                "CK_StockItems_AvailableQuantity",
                "[ReservedQuantity] <= [OnHandQuantity]");
        });

        builder.HasKey(stock => stock.ProductId);

        builder.Property(stock => stock.ProductId)
            .ValueGeneratedNever();

        builder.Property(stock => stock.OnHandQuantity)
            .IsRequired();

        builder.Property(stock => stock.ReservedQuantity)
            .IsRequired();

        builder.Property(stock => stock.CreatedAtUtc)
            .IsRequired();

        builder.Property(stock => stock.UpdatedAtUtc);

        builder.Ignore(stock => stock.AvailableQuantity);

        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();
    }
}