namespace TireManagement.DAL.Entities.Sales;

public sealed class SalesInvoiceDraftDetails
{
    public bool IsProforma { get; set; }

    public decimal TaxPercent { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; init; }
    public Guid CompanyId { get; init; }
    public Guid WarehouseId { get; init; }
    public Guid CustomerId { get; init; }
    public Guid CurrencyId { get; init; }
    public PaymentMethod PaymentMethod { get; init; } = PaymentMethod.Cash;
    public decimal PaidAmount { get; init; }
    public string? WarrantyTerms { get; set; }

    public string? Notes { get; init; }
    public IReadOnlyCollection<SalesInvoiceDetail> Details { get; init; }
        = Array.Empty<SalesInvoiceDetail>();
}
