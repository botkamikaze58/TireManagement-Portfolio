using TireManagement.BLL.VModels.Finance;

namespace TireManagement.BLL.Services.Abstraction;

public interface ICashBankAccountService
{
    Task<List<CashBankAccountDto>> GetAllAsync();
    Task<CashBankAccountDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateCashBankAccountDto model);
    Task UpdateAsync(UpdateCashBankAccountDto model);
    Task DeleteAsync(Guid id);
}
