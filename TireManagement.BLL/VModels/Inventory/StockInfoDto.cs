namespace TireManagement.BLL.VModels.Inventory;

public class StockInfoDto
{
    public decimal Quantity { get; set; }

    public decimal ReservedQuantity { get; set; }

    public decimal AvailableQuantity { get; set; }

    public decimal AverageCost { get; set; }

    public decimal LastCost { get; set; }
}