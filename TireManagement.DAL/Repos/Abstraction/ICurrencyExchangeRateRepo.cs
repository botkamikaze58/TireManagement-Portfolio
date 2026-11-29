using System;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.MasterData;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ICurrencyExchangeRateRepo : IGenericRepository<CurrencyExchangeRate>
    {
        CurrencyExchangeRate CreateRate(CurrencyExchangeRateDetails details);
        void UpdateRate(CurrencyExchangeRate rate, CurrencyExchangeRateDetails details);
        void DeleteRate(CurrencyExchangeRate rate);
        Task<CurrencyExchangeRate?> GetLatestRateAsync(Guid currencyId);
    }
}
