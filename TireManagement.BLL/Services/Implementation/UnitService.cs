using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Units;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Entities.Units;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class UnitService : IUnitService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public UnitService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<UnitDto>> GetAllAsync()
    {
        var unitQuery = _unit.Units
            .GetQueryable()
            .OrderBy(unit => unit.Code);

        return await unitQuery
            .ProjectTo<UnitDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<UnitDto?> GetByIdAsync(Guid id)
    {
        var unitQuery = _unit.Units
            .GetQueryable()
            .Where(unit => unit.Id == id);

        return await unitQuery
            .ProjectTo<UnitDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<Guid> CreateAsync(CreateUnitDto dto)
    {
        var code = dto.Code.Trim();
        if (await _unit.Units.CodeExistsAsync(code))
        {
            throw new InvalidOperationException("Unit code already exists.");
        }

        var details = _mapper.Map<UnitDetails>(dto);
        var unit = _unit.Units.CreateUnit(details);

        await _unit.Units.AddAsync(unit);
        await _unit.SaveAsync();

        return unit.Id;
    }

    public async Task UpdateAsync(UpdateUnitDto dto)
    {
        var unit = await _unit.Units.GetByIdAsync(dto.Id);
        if (unit == null)
        {
            throw new InvalidOperationException("Unit not found.");
        }

        var code = dto.Code.Trim();
        if (await _unit.Units.CodeExistsAsync(code, dto.Id))
        {
            throw new InvalidOperationException("Unit code already exists.");
        }

        var details = _mapper.Map<UnitDetails>(dto);
        _unit.Units.UpdateUnit(unit, details);

        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var unit = await _unit.Units.GetByIdAsync(id);
        if (unit == null)
        {
            throw new InvalidOperationException("Unit not found.");
        }

        _unit.Units.DeleteUnit(unit);
        await _unit.SaveAsync();
    }
}
