using TireManagement.BLL.VModels.Finance;

namespace TireManagement.BLL.Services.Abstraction;

public interface IMoneyService
{
    Task<List<MoneyDto>> GetAllAsync();
    Task<MoneyDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateMoneyDto model);
    Task UpdateAsync(UpdateMoneyDto model);
    Task ConfirmAsync(Guid id);
    Task<Guid> ReversePaymentAsync(ReversePaymentDto model);
    Task DeleteAsync(Guid id);
}
