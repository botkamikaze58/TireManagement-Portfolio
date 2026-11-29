using TireManagement.BLL.VModels.Shippers;
namespace TireManagement.BLL.Services.Abstraction;
public interface IShipperService
{
    Task<List<ShipperDto>> GetAllAsync();
    Task<ShipperDto?> GetByIdAsync(Guid id);
    Task CreateAsync(CreateShipperDto dto);
    Task UpdateAsync(UpdateShipperDto dto);
    Task DeleteAsync(Guid id);
}
