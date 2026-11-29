using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Entities.Inventory;

public class StockTransaction : BaseAuditableEntity
{
    public Guid WarehouseId { get; set; }

    public Guid ProductId { get; set; }

    public StockTransactionType TransactionType { get; set; }


    /// <summary>
    /// Positive for incoming transactions,
    /// negative for outgoing transactions.
    /// </summary>
    public decimal Quantity { get; set; }


    /// <summary>
    /// Stock balance after this transaction.
    /// </summary>
    public decimal BalanceAfter { get; set; }


    /// <summary>
    /// Unit cost at the time of transaction.
    /// </summary>
    public decimal UnitCost { get; set; }


    /// <summary>
    /// Total transaction cost.
    /// </summary>
    public decimal TotalCost { get; set; }


    /// <summary>
    /// Reference document ID.
    /// Example:
    /// Purchase ID
    /// Sale ID
    /// Transfer ID
    /// </summary>
    public Guid? ReferenceId { get; set; }


    /// <summary>
    /// Reference document number.
    /// Example:
    /// PUR-00001
    /// INV-00001
    /// TRF-00001
    /// </summary>
    public string? ReferenceNumber { get; set; }


    /// <summary>
    /// Optional notes.
    /// </summary>
    public string? Notes { get; set; }


    public virtual Warehouse Warehouse { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
