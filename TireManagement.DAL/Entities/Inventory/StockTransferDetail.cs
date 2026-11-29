using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Entities.Inventory;

public class StockTransferDetail : BaseAuditableEntity
{
    public Guid StockTransferId { get; set; }

    public Guid ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal TotalCost =>
        Quantity * UnitCost;

    public virtual StockTransfer StockTransfer { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}