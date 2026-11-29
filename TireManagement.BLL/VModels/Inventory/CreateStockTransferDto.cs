using System.ComponentModel.DataAnnotations;
namespace TireManagement.BLL.VModels.Inventory;
public class CreateStockTransferDto
{
    public DateTime TransferDate { get; set; } = DateTime.Today;
    public Guid FromWarehouseId { get; set; }
    public Guid ToWarehouseId { get; set; }
    [MaxLength(500)]
    public string? Notes { get; set; }
    public List<StockTransferDetailDto> Details { get; set; } = new();
}
