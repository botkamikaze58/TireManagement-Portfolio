namespace TireManagement.DAL.Entities.MasterData;

public sealed class CurrencyExchangeRateDetails
{
    public Guid CurrencyId { get; init; }

    public DateTime RateDate { get; init; }

    public decimal Rate { get; init; }
}
