using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.VModels.Finance;

public class MoneyDto
{
    public Guid? ReversesTransactionId { get; set; }
    public Guid? ReversalTransactionId { get; set; }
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
    public MoneyAction Action { get; set; }
    public Guid? FromAccountId { get; set; }
    public string? FromAccountName { get; set; }
    public Guid? ToAccountId { get; set; }
    public string? ToAccountName { get; set; }
    public MoneyReason? Reason { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public TransactionStatus Status { get; set; }
    public bool CanEdit => Action != MoneyAction.PreviousRecord && Status == TransactionStatus.Draft;
    public bool CanReversePayment => Status == TransactionStatus.Confirmed &&
        !ReversesTransactionId.HasValue && !ReversalTransactionId.HasValue &&
        (Reason == MoneyReason.CustomerPayment || Reason == MoneyReason.SupplierPayment);
}
