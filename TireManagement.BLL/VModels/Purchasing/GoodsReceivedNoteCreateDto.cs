using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Purchasing;

public class GoodsReceivedNoteCreateDto
{
    public Guid PurchaseInvoiceId { get; set; }
    public Guid WarehouseId { get; set; }
    [Required]
    public DateTime ReceivedDate { get; set; } = DateTime.Today;
    [Required, MaxLength(150)]
    public string ReceivedBy { get; set; } = string.Empty;
    [MaxLength(100)]
    public string? DeliveryReference { get; set; }
    [MaxLength(1000)]
    public string? Notes { get; set; }
    public List<GoodsReceivedNoteLineCreateDto> Lines { get; set; } = new();
}

public class GoodsReceivedNoteLineCreateDto
{
    public Guid PurchaseInvoiceDetailId { get; set; }
    [Range(0, 999999999)]
    public decimal Quantity { get; set; }
}
