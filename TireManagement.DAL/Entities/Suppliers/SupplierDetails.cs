namespace TireManagement.DAL.Entities.Suppliers;

public sealed record SupplierDetails
{
    public string NameEn { get; init; } = string.Empty;

    public string? TaxNumber { get; init; }

    public string? CommercialRegistration { get; init; }

    public string? ContactPerson { get; init; }

    public string? Phone { get; init; }

    public string? Mobile { get; init; }

    public string? Email { get; init; }

    public string? AddressEn { get; init; }

    public Guid CurrencyId { get; init; }

    public decimal CreditLimit { get; init; }

    public int PaymentTermsDays { get; init; }

    public bool IsActive { get; init; }
}
