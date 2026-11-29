using TireManagement.BLL.VModels.Inventory;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.BLL.Services.Abstraction;

public interface IStockTransferService
{
    Task<IEnumerable<StockTransferDto>> GetAllAsync();

    Task<StockTransferDto?> GetByIdAsync(Guid id);

    Task CreateAsync(CreateStockTransferDto model);

    Task PostAsync(Guid id);

    Task CancelAsync(Guid id);

}