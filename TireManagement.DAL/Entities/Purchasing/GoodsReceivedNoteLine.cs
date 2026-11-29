using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Purchasing;

public class GoodsReceivedNoteLine : BaseEntity
{
    public Guid GoodsReceivedNoteId { get; set; }
    public GoodsReceivedNote GoodsReceivedNote { get; set; } = null!;
    public Guid PurchaseInvoiceDetailId { get; set; }
    public PurchaseInvoiceDetail PurchaseInvoiceDetail { get; set; } = null!;
    public decimal Quantity { get; set; }
}
