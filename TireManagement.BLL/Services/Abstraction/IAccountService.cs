using TireManagement.BLL.VModels.Finance;

namespace TireManagement.BLL.Services.Abstraction;

public interface IAccountService
{
    Task<List<AccountDto>> GetAllAsync();
    Task<AccountDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateAccountDto model);
    Task UpdateAsync(UpdateAccountDto model);
    Task LinkExistingCashBankAccountsAsync();
}
