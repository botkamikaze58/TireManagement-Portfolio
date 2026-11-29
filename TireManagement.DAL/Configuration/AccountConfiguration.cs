using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.DAL.Configuration;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("LedgerAccounts", table =>
        {
            table.HasCheckConstraint("CK_LedgerAccounts_AccountType", "[AccountType] IN (1, 2, 3, 4, 5)");
            table.HasCheckConstraint("CK_LedgerAccounts_FinancialAccount", "[FinancialAccountId] IS NULL OR [AccountType] = 1");
        });

        builder.HasKey(account => account.Id);
        builder.Property(account => account.CashBankAccountId).HasColumnName("FinancialAccountId");
        builder.Property(account => account.Code).HasMaxLength(30).IsRequired();
        builder.Property(account => account.Name).HasMaxLength(200).IsRequired();
        builder.Property(account => account.RowVersion).IsRowVersion();

        builder.HasIndex(account => new { account.CompanyId, account.Code }).IsUnique();
        builder.HasIndex(account => account.CashBankAccountId)
            .IsUnique()
            .HasFilter("[FinancialAccountId] IS NOT NULL");

        builder.HasOne(account => account.Company)
            .WithMany()
            .HasForeignKey(account => account.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(account => account.CashBankAccount)
            .WithOne()
            .HasForeignKey<Account>(account => account.CashBankAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
