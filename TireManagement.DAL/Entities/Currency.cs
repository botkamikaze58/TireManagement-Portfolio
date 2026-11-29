using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Currencies;

namespace TireManagement.DAL.Entities;

public class Currency : BaseEntity
{
    public Currency() { } // EF Core

    public void Create(CurrencyDetails details)
    {
        Update(details);
    }

    public void Update(CurrencyDetails details)
    {
        if (string.IsNullOrWhiteSpace(details.Code))
            throw new ArgumentException("Currency code is required.", nameof(details.Code));

        if (string.IsNullOrWhiteSpace(details.NameEn))
            throw new ArgumentException("Currency name is required.", nameof(details.NameEn));

        if (details.DecimalPlaces < 0 || details.DecimalPlaces > 6)
            throw new ArgumentOutOfRangeException(nameof(details.DecimalPlaces), "Decimal places must be between 0 and 6.");

        Code = details.Code.Trim().ToUpperInvariant();
        NameEn = details.NameEn.Trim();
        Symbol = details.Symbol?.Trim() ?? string.Empty;
        DecimalPlaces = details.DecimalPlaces;
        IsActive = details.IsActive;
    }

    public void Delete()
    {
        IsActive = false;
    }

    public string Code { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;

    public string Symbol { get; set; } = string.Empty;

    public int DecimalPlaces { get; set; } = 2;


    public bool IsActive { get; set; } = true;
}
