using TireManagement.BLL.VModels.Purchasing;

namespace TireManagement.BLL.Services.Abstraction;

public interface ISupplierService
{
    Task<IEnumerable<SupplierDto>> GetAllAsync();

    Task<SupplierDto?> GetByIdAsync(Guid id);

    Task CreateAsync(SupplierCreateDto model);

    Task UpdateAsync(SupplierUpdateDto model);

    Task DeleteAsync(Guid id);
}
