using TireManagement.BLL.VModels.Brands;

namespace TireManagement.BLL.Services.Abstraction;

public interface IBrandService
{
    Task<IEnumerable<BrandDto>> GetAllAsync();

    Task<BrandDto?> GetByIdAsync(Guid id);

    Task<Guid> CreateAsync(CreateBrandDto dto);

    Task UpdateAsync(UpdateBrandDto dto);

    Task DeleteAsync(Guid id);
}