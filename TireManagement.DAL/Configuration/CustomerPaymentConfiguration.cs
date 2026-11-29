using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Customers;

namespace TireManagement.DAL.Configuration
{
    public class CustomerPaymentConfiguration : IEntityTypeConfiguration<CustomerPayment>
    {
        public void Configure(EntityTypeBuilder<CustomerPayment> builder)
        {
            builder.ToTable("CustomerPayments");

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
                .HasMaxLength(50);

            builder.Property(x => x.Notes)
                .HasMaxLength(500);

            builder.HasOne(x => x.Customer)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.PaymentNumber)
                .IsUnique();

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}
