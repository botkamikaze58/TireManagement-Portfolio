using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TireManagement.DAL.Entities.Purchasing;

namespace TireManagement.DAL.Configuration;

public class GoodsReceivedNoteConfiguration : IEntityTypeConfiguration<GoodsReceivedNote>
{
    public void Configure(EntityTypeBuilder<GoodsReceivedNote> builder)
    {
        builder.ToTable("GoodsReceivedNotes");
        builder.HasKey(note => note.Id);
        builder.Property(note => note.Number).HasMaxLength(40).IsRequired();
        builder.HasIndex(note => note.Number).IsUnique();
        builder.Property(note => note.ReceivedBy).HasMaxLength(150).IsRequired();
        builder.Property(note => note.DeliveryReference).HasMaxLength(100);
        builder.Property(note => note.Notes).HasMaxLength(1000);
        builder.Property(note => note.Status).IsConcurrencyToken();
        builder.Property(note => note.RowVersion).IsRowVersion();
        builder.HasOne(note => note.PurchaseInvoice).WithMany().HasForeignKey(note => note.PurchaseInvoiceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(note => note.Warehouse).WithMany().HasForeignKey(note => note.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(note => note.Lines).WithOne(line => line.GoodsReceivedNote).HasForeignKey(line => line.GoodsReceivedNoteId);
    }
}

public class GoodsReceivedNoteLineConfiguration : IEntityTypeConfiguration<GoodsReceivedNoteLine>
{
    public void Configure(EntityTypeBuilder<GoodsReceivedNoteLine> builder)
    {
        builder.ToTable("GoodsReceivedNoteLines");
        builder.HasKey(line => line.Id);
        builder.Property(line => line.Quantity).HasPrecision(18, 3);
        builder.HasIndex(line => new { line.GoodsReceivedNoteId, line.PurchaseInvoiceDetailId }).IsUnique();
        builder.HasOne(line => line.PurchaseInvoiceDetail).WithMany().HasForeignKey(line => line.PurchaseInvoiceDetailId).OnDelete(DeleteBehavior.Restrict);
    }
}
