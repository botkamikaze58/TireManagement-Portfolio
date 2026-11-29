using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IStockTransactionRepo : IGenericRepository<StockTransaction>
    {
        Task<IEnumerable<StockTransaction>> GetByProductAsync(Guid productId);
        Task<IEnumerable<StockTransaction>> GetByWarehouseAsync(Guid warehouseId);
    }
}
