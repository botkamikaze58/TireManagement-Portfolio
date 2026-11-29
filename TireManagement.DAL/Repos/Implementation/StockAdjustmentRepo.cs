using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class StockAdjustmentRepo : GenericRepository<StockAdjustment>, IStockAdjustmentRepo
    {
        public StockAdjustmentRepo(ApplicationDbContext context) : base(context) { }

        public async Task<StockAdjustment?> GetWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(a => a.Warehouse)
                .Include(a => a.Details)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
        }
    }
}
