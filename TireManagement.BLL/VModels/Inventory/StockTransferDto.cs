namespace TireManagement.BLL.VModels.Inventory;

public class StockTransferDto
{
    public StockTransferStatus Status { get; set; }
    public string FromWarehouseName { get; set; } = string.Empty;
    public string ToWarehouseName { get; set; } = string.Empty;
    public Guid Id { get; set; }

    public string TransferNumber { get; set; } = string.Empty;

    public DateTime TransferDate { get; set; }

    public Guid FromWarehouseId { get; set; }

    public Guid ToWarehouseId { get; set; }

    public string? Notes { get; set; }

    public List<StockTransferDetailDto> Details { get; set; }
        = new();
}