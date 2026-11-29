using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class StockTransferRepo : GenericRepository<StockTransfer>, IStockTransferRepo
    {
        public StockTransferRepo(ApplicationDbContext context) : base(context) { }

        public StockTransfer CreateTransfer(StockTransferDraftDetails details)
        {
            var transfer = new StockTransfer();
            transfer.CreateDraft(details);
            return transfer;
        }

        public void PostTransfer(StockTransfer transfer) => transfer.Post();
        public void CancelTransfer(StockTransfer transfer) => transfer.Cancel();

        public async Task<StockTransfer?> GetWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(t => t.FromWarehouse)
                .Include(t => t.ToWarehouse)
                .Include(t => t.Details)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
        }
    }
}
