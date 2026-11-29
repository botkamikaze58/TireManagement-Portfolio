using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class SupplierPaymentRepo : GenericRepository<SupplierPayment>, ISupplierPaymentRepo
    {
        public SupplierPaymentRepo(ApplicationDbContext context) : base(context) { }

        public async Task<SupplierPayment?> GetWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(p => p.Supplier)
                .Include(p => p.Currency)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }
    }
}
