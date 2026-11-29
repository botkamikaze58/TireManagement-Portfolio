using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.DAL.Configuration;

public class SupplierTransactionConfiguration
    : IEntityTypeConfiguration<SupplierTransaction>
{
    public void Configure(
        EntityTypeBuilder<SupplierTransaction> builder)
    {
        builder.ToTable("SupplierTransactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ExchangeRate)
            .HasPrecision(18, 6);

        builder.Property(x => x.Debit)
            .HasPrecision(18, 2);

        builder.Property(x => x.Credit)
            .HasPrecision(18, 2);

        builder.Property(x => x.Balance)
            .HasPrecision(18, 2);

        builder.Property(x => x.ReferenceType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.SupplierId,
            x.TransactionDate
        });

        builder.HasIndex(x => new
        {
            x.ReferenceType,
            x.ReferenceId
        });
    }
}