using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.DAL.Configuration;

public class TransactionLineConfiguration : IEntityTypeConfiguration<TransactionLine>
{
    public void Configure(EntityTypeBuilder<TransactionLine> builder)
    {
        builder.ToTable("JournalEntryLines", table =>
        {
            table.HasCheckConstraint("CK_JournalEntryLines_Amount",
                "([Debit] > 0 AND [Credit] = 0) OR ([Credit] > 0 AND [Debit] = 0)");
        });

        builder.HasKey(line => line.Id);
        builder.Property(line => line.TransactionId).HasColumnName("JournalEntryId");
        builder.Property(line => line.AccountId).HasColumnName("LedgerAccountId");
        builder.Property(line => line.Debit).HasPrecision(19, 4);
        builder.Property(line => line.Credit).HasPrecision(19, 4);
        builder.Property(line => line.Description).HasMaxLength(500);

        builder.HasOne(line => line.Account)
            .WithMany()
            .HasForeignKey(line => line.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // Hide lines belonging to soft-deleted drafts as well.
        builder.HasQueryFilter(line => !line.Transaction.IsDeleted);
    }
}
