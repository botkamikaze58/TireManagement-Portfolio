namespace TireManagement.BLL.VModels.Purchasing;

public class SupplierDto
{
    public Guid Id { get; set; }

    public string NameEn { get; set; } = string.Empty;

    public string? TaxNumber { get; set; }

    public string? CommercialRegistration { get; set; }

    public string? ContactPerson { get; set; }

    public string? Phone { get; set; }

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public string? AddressEn { get; set; }

    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal CreditLimit { get; set; }

    public int PaymentTermsDays { get; set; }

    public bool IsActive { get; set; }
}
