using TireManagement.DAL.Entities;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IStockAdjustmentRepo : IGenericRepository<StockAdjustment>
    {
        Task<StockAdjustment?> GetWithDetailsAsync(Guid id);
    }
}
