using TireManagement.BLL.VModels.Warehouses;

namespace TireManagement.BLL.Services.Abstraction
{
    public interface IWarehouseService
    {
        Task<IEnumerable<WarehouseDto>> GetWarehousesAsync();

        Task<WarehouseDto?> GetWarehouseByIdAsync(Guid warehouseId);

        Task<Guid> CreateWarehouseAsync(CreateWarehouseDto createDto);

        Task UpdateWarehouseAsync(UpdateWarehouseDto updateDto);

        Task DeleteWarehouseAsync(Guid warehouseId);
    }
}
