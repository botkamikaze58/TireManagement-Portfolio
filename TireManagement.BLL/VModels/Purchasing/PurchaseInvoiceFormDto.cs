using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Purchasing;

public class PurchaseInvoiceFormDto
{
    [Required(ErrorMessage = "Invoice number is required.")]
    [StringLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; } = DateTime.Today;

    public Guid CompanyId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid SupplierId { get; set; }

    public Guid CurrencyId { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? FreightCharges { get; set; }
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? AcdCharges { get; set; }
    public DateTime? ShippingDate { get; set; }
    public DateTime? EstimatedArrivalDate { get; set; }
    public Guid? ShipperId { get; set; }

    public decimal? ExchangeRate { get; set; }

    public List<PurchaseInvoiceDetailDto> Details { get; set; } = new();
}
