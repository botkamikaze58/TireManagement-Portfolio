using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class StockTransactionRepo : GenericRepository<StockTransaction>, IStockTransactionRepo
    {
        public StockTransactionRepo(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<StockTransaction>> GetByProductAsync(Guid productId)
        {
            return await _dbSet.Where(t => t.ProductId == productId).OrderByDescending(t => t.CreatedDate).ToListAsync();
        }

        public async Task<IEnumerable<StockTransaction>> GetByWarehouseAsync(Guid warehouseId)
        {
            return await _dbSet.Where(t => t.WarehouseId == warehouseId).OrderByDescending(t => t.CreatedDate).ToListAsync();
        }
    }
}
