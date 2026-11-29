using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Entities.Purchasing;

public class GoodsReceivedNote : BaseAuditableEntity
{
    public string Number { get; set; } = string.Empty;
    public Guid PurchaseInvoiceId { get; set; }
    public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public DateTime ReceivedDate { get; set; }
    public string ReceivedBy { get; set; } = string.Empty;
    public string? DeliveryReference { get; set; }
    public string? Notes { get; set; }
    public GoodsReceivedNoteStatus Status { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public ICollection<GoodsReceivedNoteLine> Lines { get; set; } = new List<GoodsReceivedNoteLine>();

    public void Create(GoodsReceivedNoteDetails details, string number)
    {
        Number = number;
        Status = GoodsReceivedNoteStatus.Draft;
        Update(details);
    }

    public void Update(GoodsReceivedNoteDetails details)
    {
        EnsureDraft();
        if (details.PurchaseInvoiceId == Guid.Empty || details.WarehouseId == Guid.Empty)
            throw new InvalidOperationException("Purchase invoice and receiving warehouse are required.");
        if (details.ReceivedDate == default || string.IsNullOrWhiteSpace(details.ReceivedBy))
            throw new InvalidOperationException("Received date and received by are required.");
        if (details.Lines.Count == 0 || details.Lines.Any(line => line.Quantity <= 0 || decimal.Round(line.Quantity, 3) != line.Quantity))
            throw new InvalidOperationException("Enter at least one received quantity, using up to three decimal places.");
        if (details.Lines.Select(line => line.PurchaseInvoiceDetailId).Distinct().Count() != details.Lines.Count)
            throw new InvalidOperationException("An invoice line cannot appear twice on the same GRN.");

        PurchaseInvoiceId = details.PurchaseInvoiceId;
        WarehouseId = details.WarehouseId;
        ReceivedDate = details.ReceivedDate.Date;
        ReceivedBy = details.ReceivedBy.Trim();
        DeliveryReference = details.DeliveryReference?.Trim();
        Notes = details.Notes?.Trim();
        Lines.Clear();
        foreach (var line in details.Lines) Lines.Add(line);
    }

    public void Confirm()
    {
        EnsureDraft();
        Status = GoodsReceivedNoteStatus.Confirmed;
        ConfirmedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        EnsureDraft();
        IsDeleted = true;
    }

    private void EnsureDraft()
    {
        if (IsDeleted || Status != GoodsReceivedNoteStatus.Draft)
            throw new InvalidOperationException("Only draft GRNs can be changed, deleted or confirmed.");
    }
}
