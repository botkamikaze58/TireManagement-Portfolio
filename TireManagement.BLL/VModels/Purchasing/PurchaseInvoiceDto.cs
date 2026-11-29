namespace TireManagement.BLL.VModels.Purchasing;

public class PurchaseInvoiceDto
{
    public Guid Id { get; set; }

    public string InvoiceNumber { get; set; }
        = string.Empty;

    public DateTime InvoiceDate { get; set; }

    public Guid CompanyId { get; set; }

    public string CompanyName { get; set; }
        = string.Empty;

    public Guid WarehouseId { get; set; }

    public string WarehouseName { get; set; }
        = string.Empty;

    public Guid SupplierId { get; set; }

    public string SupplierName { get; set; }
        = string.Empty;

    public string? ShipperName { get; set; }
    public string? ShipperContactPerson { get; set; }
    public string? ShipperPhone { get; set; }
    public string? ShipperEmail { get; set; }
    public string? ShipperAddress { get; set; }

    public Guid CurrencyId { get; set; }
    public string? SupplierAddress { get; set; }

    public string? SupplierPhone { get; set; }

    public string? SupplierEmail { get; set; }

    public string? SupplierTaxNumber { get; set; }

    public string CurrencyCode { get; set; }
        = string.Empty;

    public decimal? FreightCharges { get; set; }
    public decimal? AcdCharges { get; set; }
    public DateTime? ShippingDate { get; set; }
    public DateTime? EstimatedArrivalDate { get; set; }
    public Guid? ShipperId { get; set; }

    public decimal? ExchangeRate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal GrandTotal { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal BalanceAmount { get; set; }

    public PurchaseInvoiceStatus Status { get; set; }

    public List<PurchaseInvoiceDetailDto> Details { get; set; }
        = new();
}
