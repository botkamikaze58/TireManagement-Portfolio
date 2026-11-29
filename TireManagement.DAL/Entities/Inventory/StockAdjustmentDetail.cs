using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Entities.Inventory;

public class StockAdjustmentDetail : BaseAuditableEntity
{
    public Guid StockAdjustmentId { get; set; }

    public Guid ProductId { get; set; }

    public decimal SystemQuantity { get; set; }

    public decimal ActualQuantity { get; set; }

    public decimal DifferenceQuantity { get; set; }

    public decimal UnitCost { get; set; }

    public virtual StockAdjustment StockAdjustment { get; set; }
        = null!;

    public virtual Product Product { get; set; }
        = null!;
}