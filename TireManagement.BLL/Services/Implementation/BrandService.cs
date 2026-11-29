using AutoMapper;
using TireManagement.BLL.VModels.Brands;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class BrandService : IBrandService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public BrandService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BrandDto>> GetAllAsync()
    {
        var brands = await _unit.Brands.GetAllAsync();
        return _mapper.Map<List<BrandDto>>(brands);
    }

    public async Task<BrandDto?> GetByIdAsync(Guid id)
    {
        var brand = await _unit.Brands.GetByIdAsync(id);
        return brand is null || brand.IsDeleted ? null : _mapper.Map<BrandDto>(brand);
    }

    public async Task<Guid> CreateAsync( CreateBrandDto dto)
    {
        var name = dto.Name.Trim();
        var exists = await _unit.Brands.ExistsAsync(x => x.NameEn == name);

        if (exists)
            throw new InvalidOperationException(
                "Brand name already exists.");

        var entity = await _unit.Brands.CreateBrandAsync(
            CreateLookupCode(name), name, dto.IsActive, dto.CountryOfOrigin);

        await _unit.SaveAsync();

        return entity.Id;
    }

    public async Task UpdateAsync(
        UpdateBrandDto dto)
    {
        var entity =
            await _unit.Brands.GetByIdAsync(dto.Id);

        if (entity == null)
            throw new InvalidOperationException(
                "Brand not found.");

        var name = dto.Name.Trim();
        
        var exists = await _unit.Brands.ExistsAsync(x => x.Id != dto.Id && x.NameEn == name);

        if (exists)
            throw new InvalidOperationException(
                "Brand name already exists.");

        _unit.Brands.UpdateBrand(entity, name, dto.IsActive, dto.CountryOfOrigin);

        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity =
            await _unit.Brands.GetByIdAsync(id);

        if (entity == null)
            return;

        // ?????? ????? Business Rule
        // ???? ??? Brand ????? ???????.

        _unit.Brands.DeleteBrand(entity);

        await _unit.SaveAsync();
    }

    private static string CreateLookupCode(string name)
    {
        var letters = new string(name.Where(char.IsLetterOrDigit).Take(12).ToArray()).ToUpperInvariant();
        return $"{(string.IsNullOrEmpty(letters) ? "BRAND" : letters)}-{Guid.NewGuid():N}"[..Math.Min(30, (string.IsNullOrEmpty(letters) ? "BRAND" : letters).Length + 13)];
    }
}


