using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Inventory;

public class StockAdjustment : BaseAuditableEntity
{
    public string AdjustmentNumber { get; set; }
        = string.Empty;

    public DateTime AdjustmentDate { get; set; }

    public Guid WarehouseId { get; set; }

    public StockAdjustmentStatus Status { get; set; }

    public string? Notes { get; set; }

    public virtual Warehouse Warehouse { get; set; }
        = null!;

    public virtual ICollection<StockAdjustmentDetail> Details { get; set; }
        = new List<StockAdjustmentDetail>();
}
