using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Configuration;

public class StockTransferDetailConfiguration
    : IEntityTypeConfiguration<StockTransferDetail>
{
    public void Configure(
        EntityTypeBuilder<StockTransferDetail> builder)
    {
        builder.ToTable("StockTransferDetails");

        builder.HasKey(x => x.Id);


        builder.Property(x => x.Quantity)
            .HasPrecision(18, 3);


        builder.Property(x => x.UnitCost)
            .HasPrecision(18, 4);


        builder.HasOne(x => x.StockTransfer)
            .WithMany(x => x.Details)
            .HasForeignKey(x => x.StockTransferId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}