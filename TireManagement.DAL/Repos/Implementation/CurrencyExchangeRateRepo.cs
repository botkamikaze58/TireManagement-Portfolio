using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.MasterData;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class CurrencyExchangeRateRepo : GenericRepository<CurrencyExchangeRate>, ICurrencyExchangeRateRepo
    {
        public CurrencyExchangeRateRepo(ApplicationDbContext context) : base(context) { }

        public CurrencyExchangeRate CreateRate(CurrencyExchangeRateDetails details)
        {
            var rate = new CurrencyExchangeRate();
            rate.Create(details);
            return rate;
        }

        public void UpdateRate(CurrencyExchangeRate rate, CurrencyExchangeRateDetails details)
        {
            rate.Update(details);
        }

        public void DeleteRate(CurrencyExchangeRate rate)
        {
            rate.Delete();
        }

        public async Task<CurrencyExchangeRate?> GetLatestRateAsync(Guid currencyId)
        {
            return await _dbSet
                .Where(r => r.CurrencyId == currencyId && r.IsActive)
                .OrderByDescending(r => r.RateDate)
                .FirstOrDefaultAsync();
        }
    }
}
