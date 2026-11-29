namespace TireManagement.DAL.Entities.Finance;

public class TransactionDetails
{
    public Guid? CustomerId { get; set; }
    public Guid? SupplierId { get; set; }
    public Guid? SalesInvoiceId { get; set; }
    public Guid? PurchaseInvoiceId { get; set; }
    public DateTime EntryDate { get; set; } = DateTime.Today;
    public Guid CurrencyId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public List<TransactionLineDetails> Lines { get; set; } = new();
}
