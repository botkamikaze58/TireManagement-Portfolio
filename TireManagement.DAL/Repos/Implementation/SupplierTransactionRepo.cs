using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class SupplierTransactionRepo : GenericRepository<SupplierTransaction>, ISupplierTransactionRepo
    {
        public SupplierTransactionRepo(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<SupplierTransaction>> GetStatementAsync(Guid supplierId, Guid currencyId, DateTime? fromDate, DateTime? toDate)
        {
            var q = _dbSet.Where(t => t.SupplierId == supplierId && t.CurrencyId == currencyId && !t.IsDeleted);
            if (fromDate.HasValue) q = q.Where(t => t.TransactionDate >= fromDate.Value);
            if (toDate.HasValue) q = q.Where(t => t.TransactionDate <= toDate.Value);
            return await q.OrderBy(t => t.TransactionDate).ToListAsync();
        }
    }
}
