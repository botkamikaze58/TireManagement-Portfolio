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
    public class WarehouseRepo : GenericRepository<Warehouse>, IWarehouseRepo
    {
        public WarehouseRepo(ApplicationDbContext context) : base(context) { }

        public Warehouse CreateWarehouse(WarehouseDetails details)
        {
            var warehouse = new Warehouse();
            warehouse.Create(details);

            return warehouse;
        }

        public void UpdateWarehouse(Warehouse warehouse, WarehouseDetails details)
        {
            warehouse.Update(details);
        }

        public async Task<Warehouse?> GetMainWarehouseAsync()
        {
            return await _dbSet.FirstOrDefaultAsync(w => w.ParentWarehouseId == null && !w.IsDeleted);
        }

        public async Task<IEnumerable<Warehouse>> GetActiveWarehousesAsync()
        {
            return await _dbSet.Where(w => w.IsActive && !w.IsDeleted).ToListAsync();
        }

        public async Task<IEnumerable<Warehouse>> GetSubWarehousesAsync(Guid parentWarehouseId)
        {
            return await _dbSet.Where(w => w.ParentWarehouseId == parentWarehouseId && !w.IsDeleted).ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(w => w.Code == code && (!excludeId.HasValue || w.Id != excludeId.Value) && !w.IsDeleted);
        }
    }
}
