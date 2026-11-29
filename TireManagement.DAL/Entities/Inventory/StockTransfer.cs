using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Inventory;

public class StockTransfer : BaseAuditableEntity
{
    public void CreateDraft(StockTransferDraftDetails details)
    {
        if (string.IsNullOrWhiteSpace(details.TransferNumber) || details.TransferDate == default)
            throw new InvalidOperationException("Transfer reference and date are required.");
        if (details.FromWarehouseId == Guid.Empty || details.ToWarehouseId == Guid.Empty || details.FromWarehouseId == details.ToWarehouseId)
            throw new InvalidOperationException("Choose two different warehouses.");
        if (details.Details.Count == 0 || details.Details.Any(x => x.Quantity <= 0))
            throw new InvalidOperationException("Add products with positive quantities.");
        TransferNumber = details.TransferNumber;
        TransferDate = details.TransferDate;
        FromWarehouseId = details.FromWarehouseId;
        ToWarehouseId = details.ToWarehouseId;
        Notes = details.Notes?.Trim();
        Details = details.Details;
        Status = StockTransferStatus.Draft;
    }

    public void Post()
    {
        if (Status != StockTransferStatus.Draft || IsDeleted)
            throw new InvalidOperationException("Only active draft transfers can be posted.");
        Status = StockTransferStatus.Posted;
    }

    public void Cancel()
    {
        if (Status != StockTransferStatus.Draft || IsDeleted)
            throw new InvalidOperationException("Only draft transfers can be cancelled. Use a reverse transfer for posted stock.");
        Status = StockTransferStatus.Cancelled;
    }

    public string TransferNumber { get; set; } = string.Empty;

    public DateTime TransferDate { get; set; }

    public Guid FromWarehouseId { get; set; }

    public Guid ToWarehouseId { get; set; }

    public StockTransferStatus Status { get; set; }

    public string? Notes { get; set; }

    public virtual Warehouse FromWarehouse { get; set; } = null!;

    public virtual Warehouse ToWarehouse { get; set; } = null!;

    public virtual ICollection<StockTransferDetail> Details { get; set; }
        = new List<StockTransferDetail>();
}
