using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities;

namespace TireManagement.DAL.Configuration
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.NameEn)
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(x => x.Phone)
                .HasMaxLength(50);

            builder.Property(x => x.Mobile)
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasMaxLength(150);

            builder.Property(x => x.TaxNumber)
                .HasMaxLength(50);

            builder.Property(x => x.CommercialRegistration)
                .HasMaxLength(50);

            builder.Property(x => x.Address)
                .HasMaxLength(500);

            builder.Property(x => x.City)
                .HasMaxLength(100);

            builder.Property(x => x.CreditLimit)
                .HasPrecision(18, 2);

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}
