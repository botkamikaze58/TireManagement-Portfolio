using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities;

namespace TireManagement.DAL.Configuration;

public class CurrencyConfiguration
    : IEntityTypeConfiguration<Currency>
{
    public void Configure(
        EntityTypeBuilder<Currency> builder)
    {
        builder.ToTable("Currencies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.NameEn)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Symbol)
            .HasMaxLength(10);

        builder.Property(x => x.DecimalPlaces)
            .IsRequired();

        builder.HasIndex(x => x.Code)
            .IsUnique();
    }
}
