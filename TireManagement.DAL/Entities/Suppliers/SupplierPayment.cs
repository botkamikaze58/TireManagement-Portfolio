using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Suppliers;

public class SupplierPayment : BaseAuditableEntity
{
    public string PaymentNumber { get; set; } = string.Empty;

    public DateTime PaymentDate { get; set; }

    public Guid SupplierId { get; set; }

    public Guid CurrencyId { get; set; }

    public decimal ExchangeRate { get; set; }

    public decimal Amount { get; set; }

    public decimal BaseCurrencyAmount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }

    public SupplierPaymentStatus Status { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual Currency Currency { get; set; } = null!;
}