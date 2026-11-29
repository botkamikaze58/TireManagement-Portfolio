using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Configuration;

public class StockAdjustmentDetailConfiguration
    : IEntityTypeConfiguration<StockAdjustmentDetail>
{
    public void Configure(
        EntityTypeBuilder<StockAdjustmentDetail> builder)
    {
        builder.ToTable("StockAdjustmentDetails");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SystemQuantity)
            .HasPrecision(18, 3);

        builder.Property(x => x.ActualQuantity)
            .HasPrecision(18, 3);

        builder.Property(x => x.DifferenceQuantity)
            .HasPrecision(18, 3);

        builder.Property(x => x.UnitCost)
            .HasPrecision(18, 4);

        builder.HasOne(x => x.StockAdjustment)
            .WithMany(x => x.Details)
            .HasForeignKey(x => x.StockAdjustmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}