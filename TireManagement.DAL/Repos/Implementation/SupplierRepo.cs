using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class SupplierRepo : GenericRepository<Supplier>, ISupplierRepo
    {
        public SupplierRepo(ApplicationDbContext context) : base(context) { }

        public Supplier CreateSupplier(SupplierDetails details)
        {
            var supplier = new Supplier();
            supplier.Create(details);

            return supplier;
        }

        public void UpdateSupplier(Supplier supplier, SupplierDetails details)
        {
            supplier.Update(details);
        }

        public void DeleteSupplier(Supplier supplier)
        {
            supplier.Delete();
            _dbSet.Remove(supplier);
        }

        public async Task<IEnumerable<Supplier>> GetActiveAsync()
        {
            return await _dbSet.Where(s => s.IsActive && !s.IsDeleted).ToListAsync();
        }

        public async Task<Supplier?> GetWithCurrencyAsync(Guid id)
        {
            return await _dbSet
                .Include(s => s.Currency)
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);
        }
    }
}
