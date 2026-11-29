using TireManagement.BLL.VModels.Units;

namespace TireManagement.BLL.Services.Abstraction;

public interface IUnitService
{
    Task<IEnumerable<UnitDto>> GetAllAsync();

    Task<UnitDto?> GetByIdAsync(Guid id);

    Task<Guid> CreateAsync(CreateUnitDto dto);

    Task UpdateAsync(UpdateUnitDto dto);

    Task DeleteAsync(Guid id);
}