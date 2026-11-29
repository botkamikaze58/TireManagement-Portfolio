using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Currencies;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class CurrencyRepo : GenericRepository<Currency>, ICurrencyRepo
    {
        public CurrencyRepo(ApplicationDbContext context) : base(context) { }

        public Currency CreateCurrency(CurrencyDetails details)
        {
            var currency = new Currency();
            currency.Create(details);
            return currency;
        }

        public void UpdateCurrency(Currency currency, CurrencyDetails details)
        {
            currency.Update(details);
        }

        public void DeleteCurrency(Currency currency)
        {
            currency.Delete();
        }

        public async Task<IEnumerable<Currency>> GetActiveAsync()
        {
            return await _dbSet.Where(c => c.IsActive).ToListAsync();
        }

        public async Task<Currency?> GetByCodeAsync(string code)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Code == code && c.IsActive);
        }
    }
}
