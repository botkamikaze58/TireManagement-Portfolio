using TireManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IWarehouseRepo : IGenericRepository<Warehouse>
    {
        Warehouse CreateWarehouse(WarehouseDetails details);

        void UpdateWarehouse(Warehouse warehouse, WarehouseDetails details);

        Task<Warehouse?> GetMainWarehouseAsync();
        Task<IEnumerable<Warehouse>> GetActiveWarehousesAsync();
        Task<IEnumerable<Warehouse>> GetSubWarehousesAsync(Guid parentWarehouseId);
        Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
    }
}
