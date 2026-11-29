namespace TireManagement.DAL.Entities.Inventory;
public class StockTransferDraftDetails
{
    public string TransferNumber { get; set; } = string.Empty;
    public DateTime TransferDate { get; set; }
    public Guid FromWarehouseId { get; set; }
    public Guid ToWarehouseId { get; set; }
    public string? Notes { get; set; }
    public List<StockTransferDetail> Details { get; set; } = new();
}
