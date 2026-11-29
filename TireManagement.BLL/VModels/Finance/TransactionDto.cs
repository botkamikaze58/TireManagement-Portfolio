using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.VModels.Finance;

public class TransactionDto
{
    public Guid? ReversesTransactionId { get; set; }
    public string? ReversalReason { get; set; }
    public string? CustomerName { get; set; }
    public string? SupplierName { get; set; }
    public string? InvoiceNumber { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? SupplierId { get; set; }
    public Guid? SalesInvoiceId { get; set; }
    public Guid? PurchaseInvoiceId { get; set; }
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime EntryDate { get; set; }
    public Guid CurrencyId { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public TransactionStatus Status { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public List<TransactionLineDto> Lines { get; set; } = new();
}
