using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.MasterData;

namespace TireManagement.DAL.Configuration;

public class CurrencyExchangeRateConfiguration
    : IEntityTypeConfiguration<CurrencyExchangeRate>
{
    public void Configure(
        EntityTypeBuilder<CurrencyExchangeRate> builder)
    {
        builder.ToTable("CurrencyExchangeRates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Rate)
            .HasPrecision(18, 8)
            .IsRequired();

        builder.Property(x => x.RateDate)
            .IsRequired();

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x =>
            new
            {
                x.CurrencyId,
                x.RateDate
            });
    }
}