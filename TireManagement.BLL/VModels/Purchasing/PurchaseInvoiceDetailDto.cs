namespace TireManagement.BLL.VModels.Purchasing;

public class PurchaseInvoiceDetailDto
{
    public Guid Id { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal RemainingQuantity => Quantity - ReceivedQuantity;
    public Guid ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductNameEn { get; set; } = string.Empty;

    public string ProductNameAr { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal Total { get; set; }
}
