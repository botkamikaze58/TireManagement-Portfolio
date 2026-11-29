namespace TireManagement.BLL.VModels.Inventory;

public class StockAdjustmentDto
{
    public Guid WarehouseId { get; set; }

    public DateTime AdjustmentDate { get; set; }

    public string? Notes { get; set; }

    public List<StockAdjustmentDetailDto> Details { get; set; } = new List<StockAdjustmentDetailDto>();
}