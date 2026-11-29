using TireManagement.DAL.Entities;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IStockTransferRepo : IGenericRepository<StockTransfer>
    {
        StockTransfer CreateTransfer(StockTransferDraftDetails details);
        void PostTransfer(StockTransfer transfer);
        void CancelTransfer(StockTransfer transfer);
        Task<StockTransfer?> GetWithDetailsAsync(Guid id);
    }
}
