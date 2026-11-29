using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.DAL.Configuration;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("JournalEntries", table =>
        {
            table.HasCheckConstraint("CK_JournalEntries_Status", "[Status] IN (1, 2, 3)");
            table.HasCheckConstraint("CK_JournalEntries_Reversal",
                "([ReversesTransactionId] IS NULL AND [ReversalReason] IS NULL) OR " +
                "([ReversesTransactionId] IS NOT NULL AND [ReversesTransactionId] <> [Id] " +
                "AND [ReversalReason] IS NOT NULL AND LEN(LTRIM(RTRIM([ReversalReason]))) > 0)");
        });

        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.ReversalReason).HasMaxLength(500);
        builder.HasOne(entry => entry.ReversesTransaction)
            .WithMany()
            .HasForeignKey(entry => entry.ReversesTransactionId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(entry => entry.ReversesTransactionId)
            .IsUnique()
            .HasFilter("[ReversesTransactionId] IS NOT NULL");
        builder.HasOne(entry => entry.Customer).WithMany()
            .HasForeignKey(entry => entry.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(entry => entry.Supplier).WithMany()
            .HasForeignKey(entry => entry.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(entry => entry.SalesInvoice).WithMany()
            .HasForeignKey(entry => entry.SalesInvoiceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(entry => entry.PurchaseInvoice).WithMany()
            .HasForeignKey(entry => entry.PurchaseInvoiceId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(entry => entry.ConfirmedAt).HasColumnName("PostedAt");
        builder.Property(entry => entry.Number).HasMaxLength(50).IsRequired();
        builder.Property(entry => entry.Description).HasMaxLength(500).IsRequired();
        builder.Property(entry => entry.ReferenceNumber).HasMaxLength(100);
        builder.Property(entry => entry.EntryDate).HasColumnType("date");
        builder.Property(entry => entry.RowVersion).IsRowVersion();

        // Journal numbers remain reserved even when a draft is deleted.
        builder.HasIndex(entry => new { entry.CompanyId, entry.Number }).IsUnique();
        builder.HasIndex(entry => new { entry.CompanyId, entry.EntryDate, entry.Status });

        builder.HasOne(entry => entry.Company)
            .WithMany()
            .HasForeignKey(entry => entry.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entry => entry.Currency)
            .WithMany()
            .HasForeignKey(entry => entry.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(entry => entry.Lines)
            .WithOne(line => line.Transaction)
            .HasForeignKey(line => line.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(entry => entry.Lines)
            .HasField("_lines")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
