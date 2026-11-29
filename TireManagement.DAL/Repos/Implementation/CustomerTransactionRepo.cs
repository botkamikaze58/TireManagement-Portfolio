using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class CustomerTransactionRepo : GenericRepository<CustomerTransaction>, ICustomerTransactionRepo
    {
        public CustomerTransactionRepo(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<CustomerTransaction>> GetStatementAsync(Guid customerId, Guid currencyId, DateTime? fromDate, DateTime? toDate)
        {
            var q = _dbSet.Where(t => t.CustomerId == customerId && t.CurrencyId == currencyId && !t.IsDeleted);
            if (fromDate.HasValue) q = q.Where(t => t.TransactionDate >= fromDate.Value);
            if (toDate.HasValue) q = q.Where(t => t.TransactionDate <= toDate.Value);
            return await q.OrderBy(t => t.TransactionDate).ToListAsync();
        }
    }
}
