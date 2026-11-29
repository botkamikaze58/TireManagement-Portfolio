using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Purchasing;

namespace TireManagement.DAL.Configuration;

public class PurchaseInvoiceDetailConfiguration
    : IEntityTypeConfiguration<PurchaseInvoiceDetail>
{
    public void Configure(
        EntityTypeBuilder<PurchaseInvoiceDetail> builder)
    {
        builder.ToTable("PurchaseInvoiceDetails");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.ReceivedQuantity).HasPrecision(18, 3).IsConcurrencyToken();

        builder.Property(x => x.Quantity)
            .HasPrecision(18, 3);

        builder.Property(x => x.UnitCost)
            .HasPrecision(18, 4);

        builder.Property(x => x.Total)
            .HasPrecision(18, 2);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
