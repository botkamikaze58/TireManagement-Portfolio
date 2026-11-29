using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.DAL.Configuration;

public class SupplierPaymentConfiguration
    : IEntityTypeConfiguration<SupplierPayment>
{
    public void Configure(
        EntityTypeBuilder<SupplierPayment> builder)
    {
        builder.ToTable("SupplierPayments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PaymentNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ExchangeRate)
            .HasPrecision(18, 6);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.BaseCurrencyAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.HasIndex(x =>
            x.PaymentNumber)
            .IsUnique();

        builder.HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}