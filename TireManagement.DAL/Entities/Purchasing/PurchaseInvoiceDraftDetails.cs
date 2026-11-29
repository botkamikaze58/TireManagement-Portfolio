namespace TireManagement.DAL.Entities.Purchasing;

public sealed class PurchaseInvoiceDraftDetails
{
    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; init; }

    public Guid CompanyId { get; init; }

    public Guid WarehouseId { get; init; }

    public Guid SupplierId { get; init; }

    public Guid CurrencyId { get; init; }

    public decimal? FreightCharges { get; set; }
    public decimal? AcdCharges { get; set; }
    public DateTime? ShippingDate { get; set; }
    public DateTime? EstimatedArrivalDate { get; set; }
    public Guid? ShipperId { get; set; }

    public decimal? ExchangeRate { get; init; }

    public IReadOnlyCollection<PurchaseInvoiceDetail> Details { get; init; }
        = Array.Empty<PurchaseInvoiceDetail>();
}
