using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.MasterData;

namespace TireManagement.DAL.Entities.MasterData;

public class CurrencyExchangeRate : BaseEntity
{
    public void Create(CurrencyExchangeRateDetails details)
    {
        Update(details);
        IsActive = true;
    }

    public void Update(CurrencyExchangeRateDetails details)
    {
        if (details.CurrencyId == Guid.Empty)
            throw new ArgumentException("Currency is required.", nameof(details.CurrencyId));

        if (details.RateDate == default)
            throw new ArgumentException("Rate date is required.", nameof(details.RateDate));

        if (details.Rate <= 0)
            throw new ArgumentOutOfRangeException(nameof(details.Rate), "Exchange rate must be greater than zero.");

        CurrencyId = details.CurrencyId;
        RateDate = details.RateDate.Date;
        Rate = details.Rate;
    }

    public void Delete()
    {
        IsActive = false;
    }

    public Guid CurrencyId { get; set; }

    public DateTime RateDate { get; set; }

    public decimal Rate { get; set; }

    public virtual Currency Currency { get; set; }
        = null!;
    public bool IsActive { get; set; } = true;
}
