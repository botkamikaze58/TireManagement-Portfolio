using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Sales;

namespace TireManagement.DAL.Configuration
{
    public class SalesInvoiceDetailConfiguration : IEntityTypeConfiguration<SalesInvoiceDetail>
    {
        public void Configure(EntityTypeBuilder<SalesInvoiceDetail> builder)
        {
            builder.ToTable("SalesInvoiceDetails");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Quantity)
                .HasPrecision(18, 3);

            builder.Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.DiscountAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.TaxPercent)
                .HasPrecision(5, 2);

            builder.Property(x => x.TaxAmount)
                .HasPrecision(18, 2);

            builder.Property(x => x.Total)
                .HasPrecision(18, 2);

            builder.Property(x => x.Notes)
                .HasMaxLength(250);

            builder.HasOne(x => x.SalesInvoice)
                .WithMany(x => x.Details)
                .HasForeignKey(x => x.SalesInvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
