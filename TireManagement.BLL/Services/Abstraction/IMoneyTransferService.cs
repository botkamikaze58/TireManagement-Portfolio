using TireManagement.BLL.VModels.Finance;

namespace TireManagement.BLL.Services.Abstraction;

public interface IMoneyTransferService
{
    Task<List<MoneyTransferDto>> GetAllAsync();
    Task<MoneyTransferDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateMoneyTransferDto model);
    Task UpdateAsync(UpdateMoneyTransferDto model);
    Task ConfirmAsync(Guid id);
    Task DeleteAsync(Guid id);
}
