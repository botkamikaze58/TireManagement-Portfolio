using TireManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IWarehouseStockRepo : IGenericRepository<WarehouseStock>
    {
        Task<WarehouseStock?> GetStockAsync(Guid warehouseId, Guid productId);
        Task<IEnumerable<WarehouseStock>> GetByWarehouseAsync(Guid warehouseId);
    }
}
