namespace TireManagement.BLL.VModels.Inventory;

public class StockTransferDetailDto
{
    public Guid ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductNameAr { get; set; } = string.Empty;

    public string ProductNameEn { get; set; } = string.Empty;

    public decimal AvailableQuantity { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }
}