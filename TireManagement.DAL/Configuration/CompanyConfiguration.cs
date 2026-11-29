using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities;

namespace TireManagement.DAL.Configuration;

public class CompanyConfiguration
    : IEntityTypeConfiguration<Company>
{
    public void Configure(
        EntityTypeBuilder<Company> builder)
    {
        builder.Property(x => x.SecondPhone).HasMaxLength(30);
        builder.Property(x => x.Fax).HasMaxLength(30);
        builder.Property(x => x.BusinessActivity).HasMaxLength(200);
        builder.ToTable("Companies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NameEn)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.NameAr)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.TaxNumber)
            .HasMaxLength(50);

        builder.Property(x => x.CommercialRegistration)
            .HasMaxLength(50);

        builder.Property(x => x.Phone)
            .HasMaxLength(30);

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.AddressEn)
            .HasMaxLength(500);

        builder.Property(x => x.AddressAr)
            .HasMaxLength(500);

        builder.HasOne(x => x.BaseCurrency)
            .WithMany()
            .HasForeignKey(x => x.BaseCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}