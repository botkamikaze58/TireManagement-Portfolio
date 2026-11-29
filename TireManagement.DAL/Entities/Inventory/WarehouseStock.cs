using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Entities.Inventory;

public class WarehouseStock : BaseAuditableEntity
{
    public Guid WarehouseId { get; set; }

    public Guid ProductId { get; set; }


    /// <summary>
    /// Current physical quantity
    /// </summary>
    public decimal Quantity { get; set; }


    /// <summary>
    /// Reserved quantity
    /// Used later for sales orders/reservations
    /// </summary>
    public decimal ReservedQuantity { get; set; }


    /// <summary>
    /// Available quantity = Quantity - ReservedQuantity
    /// </summary>
    public decimal AvailableQuantity =>
        Quantity - ReservedQuantity;


    /// <summary>
    /// Average cost of the current stock
    /// </summary>
    public decimal AverageCost { get; set; }


    /// <summary>
    /// Last purchase cost
    /// </summary>
    public decimal LastCost { get; set; }


    public virtual Warehouse Warehouse { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
