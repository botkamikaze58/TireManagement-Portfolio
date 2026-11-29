namespace TireManagement.BLL.VModels.Inventory;

public class StockCardDto
{
    public DateTime Date { get; set; }

    public StockTransactionType TransactionType { get; set; }

    public string? TransactionTypeNameAr { get; set; }

    public string? TransactionTypeNameEn { get; set; }


    public Guid? ReferenceId { get; set; }

    public string? ReferenceNumber { get; set; }

    public decimal Quantity { get; set; }

    public decimal Balance { get; set; }


    public decimal UnitCost { get; set; }

    public decimal TotalCost { get; set; }


    public string? Notes { get; set; }
}