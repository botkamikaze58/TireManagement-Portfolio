using TireManagement.BLL.VModels.Inventory;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.BLL.Services.Abstraction;

public interface IStockAdjustmentService
{
    Task<IEnumerable<StockAdjustment>> GetAllAsync();

    Task<StockAdjustment?> GetByIdAsync(Guid id);

    Task CreateAsync(StockAdjustmentDto model);

    Task PostAsync(Guid id);

    Task CancelAsync(Guid id);
}