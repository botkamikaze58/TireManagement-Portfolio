namespace TireManagement.DAL.Entities.Purchasing;

public class GoodsReceivedNoteDetails
{
    public Guid PurchaseInvoiceId { get; set; }
    public Guid WarehouseId { get; set; }
    public DateTime ReceivedDate { get; set; }
    public string ReceivedBy { get; set; } = string.Empty;
    public string? DeliveryReference { get; set; }
    public string? Notes { get; set; }
    public List<GoodsReceivedNoteLine> Lines { get; set; } = new();
}
