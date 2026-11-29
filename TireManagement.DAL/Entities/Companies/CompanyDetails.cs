namespace TireManagement.DAL.Entities.Companies;

public sealed record CompanyDetails
{
    public string NameEn { get; init; } = string.Empty;

    public string NameAr { get; init; } = string.Empty;

    public string? TaxNumber { get; init; }

    public string? CommercialRegistration { get; init; }

    public string? SecondPhone { get; init; }

    public string? Fax { get; init; }

    public string? BusinessActivity { get; init; }

    public string? Phone { get; init; }

    public string? Email { get; init; }

    public string? AddressEn { get; init; }

    public string? AddressAr { get; init; }

    public Guid BaseCurrencyId { get; init; }
}
