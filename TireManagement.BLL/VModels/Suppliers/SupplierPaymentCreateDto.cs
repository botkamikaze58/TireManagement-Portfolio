namespace TireManagement.BLL.VModels.Suppliers;

public class SupplierPaymentCreateDto
{
    public DateTime PaymentDate { get; set; }

    public Guid SupplierId { get; set; }

    public Guid CurrencyId { get; set; }

    public decimal ExchangeRate { get; set; }

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }
}