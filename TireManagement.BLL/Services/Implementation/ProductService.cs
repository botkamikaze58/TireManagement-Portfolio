using AutoMapper;
using TireManagement.BLL.VModels.Products;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var entities = await _unit.Products.GetAllWithLookupsAsync();
        var products = _mapper.Map<List<ProductDto>>(entities);
        return products;
    }

    public async Task<IEnumerable<ProductDto>> GetByTypeAsync(ProductType productType)
    {
        var entities = await _unit.Products.GetAllWithLookupsAsync(productType);
        var products = _mapper.Map<List<ProductDto>>(entities);
        return products;
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var entity = await _unit.Products.GetByIdWithLookupsAsync(id);
        var product = entity is null ? null : _mapper.Map<ProductDto>(entity);
        return product;
    }

    public async Task<ProductDto?> GetByCodeAsync(string code)
    {
        var entity = await _unit.Products.GetByCodeWithLookupsAsync(code.Trim());
        var product = entity is null ? null : _mapper.Map<ProductDto>(entity);
        return product;
    }

    public async Task<Guid> CreateAsync(CreateProductDto dto)
    {
        await ValidateLookupsAsync(dto.CategoryId, dto.BrandId, dto.UnitId);
        var name = dto.Name.Trim();
        var code = dto.Code.Trim();
        if (await _unit.Products.ExistsAsync(x => x.NameEn.Trim().ToUpper() == name.ToUpper()))
            throw new InvalidOperationException("Product name already exists.");

        var entity = await _unit.Products.CreateProductAsync(code, name,dto.CategoryId, dto.BrandId, dto.UnitId, dto.IsActive);
        await _unit.SaveAsync();
        return entity.Id;
    }

    public async Task UpdateAsync(UpdateProductDto dto)
    {
        var entity = await _unit.Products.GetByIdAsync(dto.Id)
            ?? throw new InvalidOperationException("Product not found.");
        await ValidateLookupsAsync(dto.CategoryId, dto.BrandId, dto.UnitId);

        var name = dto.Name.Trim();
        var code = dto.Code.Trim();
        if (await _unit.Products.ExistsAsync(x => x.Id != dto.Id && x.NameEn.Trim().ToUpper() == name.ToUpper()))
            throw new InvalidOperationException("Product name already exists.");

        _unit.Products.UpdateProduct(entity, code, name, dto.CategoryId, dto.BrandId, dto.UnitId, dto.IsActive);
        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _unit.Products.GetByIdAsync(id);
        if (entity == null) return;
        _unit.Products.SoftDeleteProduct(entity);
        await _unit.SaveAsync();
    }

    private async Task ValidateLookupsAsync(Guid categoryId, Guid? brandId, Guid unitId)
    {
        if (!await _unit.Categories.ExistsAsync(x => x.Id == categoryId && x.IsActive))
            throw new InvalidOperationException("Selected category is invalid.");
        if (brandId.HasValue && !await _unit.Brands.ExistsAsync(x => x.Id == brandId.Value && x.IsActive))
            throw new InvalidOperationException("Selected brand is invalid.");
        if (!await _unit.Units.ExistsAsync(x => x.Id == unitId && x.IsActive))
            throw new InvalidOperationException("Selected unit is invalid.");
    }

}
