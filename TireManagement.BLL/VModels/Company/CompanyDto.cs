namespace TireManagement.BLL.VModels.Company;

public class CompanyDto
{
    public Guid Id { get; set; }

    public string NameEn { get; set; } = string.Empty;

    public string NameAr { get; set; } = string.Empty;

    public string? TaxNumber { get; set; }

    public string? CommercialRegistration { get; set; }

    public string? SecondPhone { get; set; }

    public string? Fax { get; set; }

    public string? BusinessActivity { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? AddressEn { get; set; }

    public string? AddressAr { get; set; }

    public Guid BaseCurrencyId { get; set; }

    public string BaseCurrencyCode { get; set; }
        = string.Empty;

    public string BaseCurrencyNameEn { get; set; }
        = string.Empty;

    public bool IsActive { get; set; }
}
