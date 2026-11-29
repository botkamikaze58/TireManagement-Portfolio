namespace TireManagement.BLL.VModels.Inventory;

public class StockInquiryDto
{
    public Guid WarehouseId { get; set; }

    public string WarehouseNameAr { get; set; } = string.Empty;

    public string WarehouseNameEn { get; set; } = string.Empty;


    public Guid ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public string ProductNameAr { get; set; } = string.Empty;

    public string ProductNameEn { get; set; } = string.Empty;


    public string? TireSize { get; set; }


    public decimal Quantity { get; set; }

    public decimal ReservedQuantity { get; set; }

    public decimal AvailableQuantity { get; set; }


    public decimal AverageCost { get; set; }

    public decimal LastCost { get; set; }


    public decimal StockValue =>
        Quantity * AverageCost;
}