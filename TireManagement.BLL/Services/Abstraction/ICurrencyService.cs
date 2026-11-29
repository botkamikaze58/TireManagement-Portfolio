using TireManagement.BLL.VModels.Currency;

namespace TireManagement.BLL.Services.Abstraction;

public interface ICurrencyService
{
    Task<IEnumerable<CurrencyDto>> GetAllAsync();

    Task<CurrencyDto?> GetByIdAsync(Guid id);

    Task CreateAsync(CurrencyCreateDto model);

    Task UpdateAsync(CurrencyUpdateDto model);

    Task DeleteAsync(Guid id);
}
