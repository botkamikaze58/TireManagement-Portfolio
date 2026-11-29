using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.DAL.Configuration;

public class CashBankAccountConfiguration : IEntityTypeConfiguration<CashBankAccount>
{
    public void Configure(EntityTypeBuilder<CashBankAccount> builder)
    {
        builder.ToTable("FinancialAccounts", table =>
        {
            table.HasCheckConstraint("CK_FinancialAccounts_AccountType",
                "([AccountType] = 1 AND [WarehouseId] IS NOT NULL AND [BankName] IS NULL AND [BankAccountNumber] IS NULL) OR " +
                "([AccountType] = 2 AND [WarehouseId] IS NULL AND [BankName] IS NOT NULL AND LEN(LTRIM(RTRIM([BankName]))) > 0)");
        });

        builder.HasKey(account => account.Id);
        builder.Property(account => account.Code).HasMaxLength(30).IsRequired();
        builder.Property(account => account.Name).HasMaxLength(200).IsRequired();
        builder.Property(account => account.BankName).HasMaxLength(200);
        builder.Property(account => account.BankAccountNumber).HasMaxLength(100);
        builder.Property(account => account.RowVersion).IsRowVersion();

        // Codes identify accounts, including accounts that have been deactivated.
        builder.HasIndex(account => new { account.CompanyId, account.Code })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // A warehouse has one treasury per currency; bank accounts are shared.
        builder.HasIndex(account => new { account.CompanyId, account.WarehouseId, account.CurrencyId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0 AND [AccountType] = 1 AND [WarehouseId] IS NOT NULL");

        builder.HasOne(account => account.Company)
            .WithMany()
            .HasForeignKey(account => account.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(account => account.Currency)
            .WithMany()
            .HasForeignKey(account => account.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(account => account.Warehouse)
            .WithMany()
            .HasForeignKey(account => account.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
