using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Companies;

public class Company : BaseEntity
{
    public Company() { } // EF Core

    public void Create(CompanyDetails details)
    {
        Update(details);
        IsDeleted = false;
    }

    public void Update(CompanyDetails details)
    {
        if (string.IsNullOrWhiteSpace(details.NameEn))
            throw new ArgumentException("English company name is required.", nameof(details.NameEn));

        if (string.IsNullOrWhiteSpace(details.NameAr))
            throw new ArgumentException("Arabic company name is required.", nameof(details.NameAr));

        if (details.BaseCurrencyId == Guid.Empty)
            throw new ArgumentException("Base currency is required.", nameof(details.BaseCurrencyId));

        NameEn = details.NameEn.Trim();
        NameAr = details.NameAr.Trim();
        TaxNumber = details.TaxNumber?.Trim();
        CommercialRegistration = details.CommercialRegistration?.Trim();
        AddressEn = details.AddressEn?.Trim();
        AddressAr = details.AddressAr?.Trim();
        Phone = details.Phone?.Trim();
        SecondPhone = details.SecondPhone?.Trim();
        Fax = details.Fax?.Trim();
        BusinessActivity = details.BusinessActivity?.Trim();

        Email = details.Email?.Trim();
        BaseCurrencyId = details.BaseCurrencyId;
    }

    public void Delete()
    {
        IsDeleted = true;
    }

    public string NameEn { get; set; } = string.Empty;

    public string NameAr { get; set; } = string.Empty;

    public string? TaxNumber { get; set; }

    public string? CommercialRegistration { get; set; }

    public string? AddressEn { get; set; }

    public string? AddressAr { get; set; }

    public string? SecondPhone { get; set; }

    public string? Fax { get; set; }

    public string? BusinessActivity { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public Guid BaseCurrencyId { get; set; }

    public virtual Currency BaseCurrency { get; set; }
        = null!;

    public bool IsDeleted { get; set; }
}
