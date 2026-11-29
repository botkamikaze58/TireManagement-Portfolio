using TireManagement.BLL.VModels.Currency;

namespace TireManagement.BLL.Services.Abstraction;

public interface ICurrencyExchangeRateService
{
    Task<IEnumerable<CurrencyExchangeRateDto>>
        GetAllExchangeRatesAsync();

    Task<CurrencyExchangeRateDto?>
        GetExchangeRateByIdAsync(Guid exchangeRateId);

    Task CreateExchangeRateAsync(
        CurrencyExchangeRateCreateDto createDto);

    Task UpdateExchangeRateAsync(
        CurrencyExchangeRateUpdateDto updateDto);

    Task DeleteExchangeRateAsync(Guid exchangeRateId);

    Task<decimal?> GetRateForCurrencyOnDateAsync(
        Guid currencyId,
        DateTime requestedDate);
}
