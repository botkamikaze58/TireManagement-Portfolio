using TireManagement.DAL.Entities.Purchasing;

namespace TireManagement.BLL.VModels.Purchasing;

public class GoodsReceivedNoteDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public Guid PurchaseInvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public DateTime ReceivedDate { get; set; }
    public string ReceivedBy { get; set; } = string.Empty;
    public string? DeliveryReference { get; set; }
    public string? Notes { get; set; }
    public GoodsReceivedNoteStatus Status { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public List<GoodsReceivedNoteLineDto> Lines { get; set; } = new();
}

public class GoodsReceivedNoteLineDto
{
    public Guid PurchaseInvoiceDetailId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
}
