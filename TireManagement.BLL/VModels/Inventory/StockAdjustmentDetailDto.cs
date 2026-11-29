namespace TireManagement.BLL.VModels.Inventory;

public class StockAdjustmentDetailDto
{
    public Guid ProductId { get; set; }

    public decimal SystemQuantity { get; set; }

    public decimal ActualQuantity { get; set; }

    public decimal UnitCost { get; set; }
}