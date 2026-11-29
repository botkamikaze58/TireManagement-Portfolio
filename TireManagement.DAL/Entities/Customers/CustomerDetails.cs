namespace TireManagement.DAL.Entities.Customers;

public sealed record CustomerDetails
{
    public string Code { get; init; } = string.Empty;

    public string NameEn { get; init; } = string.Empty;

    public string? Phone { get; init; }

    public string? Mobile { get; init; }

    public string? Email { get; init; }

    public string? TaxNumber { get; init; }

    public string? CommercialRegistration { get; init; }

    public string? Address { get; init; }

    public string? City { get; init; }

    public CustomerType CustomerType { get; init; }

    public decimal CreditLimit { get; init; }

    public int PaymentTermsDays { get; init; }

    public bool IsActive { get; init; }
}
