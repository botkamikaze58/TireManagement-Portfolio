using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Currencies;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ICurrencyRepo : IGenericRepository<Currency>
    {
        Currency CreateCurrency(CurrencyDetails details);
        void UpdateCurrency(Currency currency, CurrencyDetails details);
        void DeleteCurrency(Currency currency);
        Task<IEnumerable<Currency>> GetActiveAsync();
        Task<Currency?> GetByCodeAsync(string code);
    }
}
