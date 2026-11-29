using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Suppliers;

public class SupplierTransaction : BaseAuditableEntity
{
    public Guid SupplierId { get; set; }

    public Guid? CurrencyId { get; set; }

    public decimal ExchangeRate { get; set; }

    public DateTime TransactionDate { get; set; }

    public SupplierTransactionType TransactionType { get; set; }

    public decimal Debit { get; set; }

    public decimal Credit { get; set; }

    public decimal Balance { get; set; }

    public string ReferenceType { get; set; }
        = string.Empty;

    public Guid ReferenceId { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual Currency? Currency { get; set; }
}