using TireManagement.BLL.VModels.Company;

namespace TireManagement.BLL.Services.Abstraction;

public interface ICompanyService
{
    Task<IEnumerable<CompanyDto>> GetAllAsync();

    Task<CompanyDto?> GetByIdAsync(Guid id);

    Task CreateAsync(CompanyCreateDto model);

    Task UpdateAsync(CompanyUpdateDto model);

    Task DeleteAsync(Guid id);
}
