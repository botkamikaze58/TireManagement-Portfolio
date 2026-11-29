using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities;

namespace TireManagement.DAL.Configuration
{
    public class SupplierConfiguration
    : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(
            EntityTypeBuilder<Supplier> builder)
        {
            builder.ToTable("Suppliers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NameEn)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.TaxNumber)
                .HasMaxLength(50);

            builder.Property(x => x.CommercialRegistration)
                .HasMaxLength(50);

            builder.Property(x => x.ContactPerson)
                .HasMaxLength(150);

            builder.Property(x => x.Phone)
                .HasMaxLength(30);

            builder.Property(x => x.Mobile)
                .HasMaxLength(30);

            builder.Property(x => x.Email)
                .HasMaxLength(150);

            builder.Property(x => x.AddressEn)
                .HasMaxLength(500);

            builder.Property(x => x.CreditLimit)
                .HasPrecision(18, 2);

            builder.Property(x => x.PaymentTermsDays)
                .IsRequired();

            builder.HasOne(x => x.Currency)
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
