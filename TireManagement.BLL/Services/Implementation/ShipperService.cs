using AutoMapper;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Shippers;
using TireManagement.DAL.Entities.Shipping;
using TireManagement.DAL.Repos.Abstraction;
namespace TireManagement.BLL.Services.Implementation;
public class ShipperService : IShipperService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public ShipperService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<List<ShipperDto>> GetAllAsync()
    {
        var shippers = await _unit.Shippers.GetAllAsync();
        return _mapper.Map<List<ShipperDto>>(shippers.OrderBy(x => x.Name));
    }
    public async Task<ShipperDto?> GetByIdAsync(Guid id)
    {
        var shipper = await _unit.Shippers.GetByIdAsync(id);
        return shipper is null || shipper.IsDeleted ? null : _mapper.Map<ShipperDto>(shipper);
    }
    public async Task CreateAsync(CreateShipperDto dto)
    {
        await ValidateNameAsync(dto.Name);
        var details = _mapper.Map<ShipperDetails>(dto);
        var shipper = _unit.Shippers.CreateShipper(details);
        await _unit.Shippers.AddAsync(shipper);
        await _unit.SaveAsync();
    }
    public async Task UpdateAsync(UpdateShipperDto dto)
    {
        var shipper = await _unit.Shippers.GetByIdAsync(dto.Id);
        if (shipper is null || shipper.IsDeleted)
            throw new InvalidOperationException("Shipper not found.");
        await ValidateNameAsync(dto.Name, dto.Id);
        var details = _mapper.Map<ShipperDetails>(dto);
        _unit.Shippers.UpdateShipper(shipper, details);
        await _unit.SaveAsync();
    }
    public async Task DeleteAsync(Guid id)
    {
        var shipper = await _unit.Shippers.GetByIdAsync(id);
        if (shipper is null || shipper.IsDeleted)
            throw new InvalidOperationException("Shipper not found.");
        if (await _unit.PurchaseInvoices.ExistsAsync(x => x.ShipperId == id && !x.IsDeleted))
            throw new InvalidOperationException("This shipper is used by an invoice. Deactivate it instead.");
        _unit.Shippers.DeleteShipper(shipper);
        await _unit.SaveAsync();
    }
    private async Task ValidateNameAsync(string name, Guid? currentId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Shipper name is required.");
        var normalizedName = name.Trim().ToUpper();
        if (await _unit.Shippers.ExistsAsync(x => x.Id != currentId && x.Name.ToUpper() == normalizedName))
            throw new InvalidOperationException("Shipper name already exists.");
    }
}
