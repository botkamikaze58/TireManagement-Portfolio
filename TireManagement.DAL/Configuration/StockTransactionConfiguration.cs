using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Configuration;

public class StockTransactionConfiguration
    : IEntityTypeConfiguration<StockTransaction>
{
    public void Configure(
        EntityTypeBuilder<StockTransaction> builder)
    {
        builder.ToTable("StockTransactions");

        builder.HasKey(x => x.Id);


        builder.Property(x => x.Quantity)
            .HasPrecision(18, 3);


        builder.Property(x => x.BalanceAfter)
            .HasPrecision(18, 3);


        builder.Property(x => x.UnitCost)
            .HasPrecision(18, 4);


        builder.Property(x => x.TotalCost)
            .HasPrecision(18, 4);


        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(50);


        builder.Property(x => x.Notes)
            .HasMaxLength(500);


        builder.Property(x => x.TransactionType)
            .HasConversion<int>();


        // Warehouse

        builder.HasOne(x => x.Warehouse)
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);


        // Product

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);


        // Useful indexes

        builder.HasIndex(x =>
            new
            {
                x.WarehouseId,
                x.ProductId,
                x.CreatedDate
            });


        builder.HasIndex(x => x.ReferenceId);


        builder.HasIndex(x => x.TransactionType);
    }
}