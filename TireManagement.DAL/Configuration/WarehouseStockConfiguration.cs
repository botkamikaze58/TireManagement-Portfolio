using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Configuration;

public class WarehouseStockConfiguration
    : IEntityTypeConfiguration<WarehouseStock>
{
    public void Configure(
        EntityTypeBuilder<WarehouseStock> builder)
    {
        builder.ToTable("WarehouseStocks");

        builder.HasKey(x => x.Id);


        builder.Property(x => x.Quantity)
            .IsConcurrencyToken()
            .HasPrecision(18, 3);

        builder.Property(x => x.ReservedQuantity)
            .HasPrecision(18, 3);

        builder.Property(x => x.AverageCost)
            .HasPrecision(18, 4);

        builder.Property(x => x.LastCost)
            .HasPrecision(18, 4);


        // Warehouse relationship

        builder.HasOne(x => x.Warehouse)
            .WithMany(x => x.Stocks)
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);


        // Product relationship

        builder.HasOne(x => x.Product)
            .WithMany(x => x.WarehouseStocks)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);


        // One product can have only
        // one stock record per warehouse.

        builder.HasIndex(x =>
            new
            {
                x.WarehouseId,
                x.ProductId
            })
            .IsUnique();
    }
}