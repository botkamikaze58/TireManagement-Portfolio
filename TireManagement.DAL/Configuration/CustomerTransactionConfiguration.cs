using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Customers;

namespace TireManagement.DAL.Configuration
{
    public class CustomerTransactionConfiguration : IEntityTypeConfiguration<CustomerTransaction>
    {
        public void Configure(EntityTypeBuilder<CustomerTransaction> builder)
        {
            builder.ToTable("CustomerTransactions");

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
                .HasMaxLength(50);

            builder.Property(x => x.Notes)
                .HasMaxLength(500);

            builder.HasOne(x => x.Customer)
                .WithMany(x => x.Transactions)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}
