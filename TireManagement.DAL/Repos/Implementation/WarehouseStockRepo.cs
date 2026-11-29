using TireManagement.DAL.Entities;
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
    public class WarehouseStockRepo : GenericRepository<WarehouseStock>, IWarehouseStockRepo
    {
        public WarehouseStockRepo(ApplicationDbContext context) : base(context) { }

        public async Task<WarehouseStock?> GetStockAsync(Guid warehouseId, Guid productId)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.WarehouseId == warehouseId && s.ProductId == productId);
        }

        public async Task<IEnumerable<WarehouseStock>> GetByWarehouseAsync(Guid warehouseId)
        {
            return await _dbSet.Include(s => s.Product).Where(s => s.WarehouseId == warehouseId).ToListAsync();
        }
    }
}
