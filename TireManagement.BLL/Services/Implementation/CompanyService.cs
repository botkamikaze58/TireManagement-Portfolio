using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Company;
using TireManagement.DAL.Entities.Companies;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public CompanyService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CompanyDto>> GetAllAsync()
    {
        var companyQuery = _unit.Companies
            .GetQueryable()
            .Where(company => !company.IsDeleted)
            .OrderBy(company => company.NameEn);

        return await companyQuery
            .ProjectTo<CompanyDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<CompanyDto?> GetByIdAsync(Guid id)
    {
        var companyQuery = _unit.Companies
            .GetQueryable()
            .Where(company => company.Id == id && !company.IsDeleted);

        return await companyQuery
            .ProjectTo<CompanyDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(CompanyCreateDto model)
    {
        Validate(model.NameEn, model.NameAr, model.BaseCurrencyId);
        await EnsureBaseCurrencyIsActiveAsync(model.BaseCurrencyId);

        var companyAlreadyExists = await _unit.Companies
            .ExistsAsync(company => !company.IsDeleted);

        if (companyAlreadyExists)
        {
            throw new InvalidOperationException("Only one company can be configured.");
        }

        var details = _mapper.Map<CompanyDetails>(model);
        var company = _unit.Companies.CreateCompany(details);

        await _unit.Companies.AddAsync(company);
        await _unit.SaveAsync();
    }

    public async Task UpdateAsync(CompanyUpdateDto model)
    {
        Validate(model.NameEn, model.NameAr, model.BaseCurrencyId);

        var company = await _unit.Companies.GetByIdAsync(model.Id);
        if (company == null || company.IsDeleted)
        {
            throw new InvalidOperationException("Company not found.");
        }

        await EnsureBaseCurrencyIsActiveAsync(model.BaseCurrencyId);

        var details = _mapper.Map<CompanyDetails>(model);
        _unit.Companies.UpdateCompany(company, details);

        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var company = await _unit.Companies.GetByIdAsync(id);
        if (company == null || company.IsDeleted)
        {
            throw new InvalidOperationException("Company not found.");
        }

        _unit.Companies.DeleteCompany(company);
        await _unit.SaveAsync();
    }

    private async Task EnsureBaseCurrencyIsActiveAsync(Guid currencyId)
    {
        var currency = await _unit.Currencies.GetByIdAsync(currencyId);
        if (currency == null || !currency.IsActive)
        {
            throw new InvalidOperationException("Base currency not found or inactive.");
        }
    }

    private static void Validate(string nameEn, string nameAr, Guid baseCurrencyId)
    {
        if (string.IsNullOrWhiteSpace(nameEn))
        {
            throw new InvalidOperationException("English company name is required.");
        }

        if (string.IsNullOrWhiteSpace(nameAr))
        {
            throw new InvalidOperationException("Arabic company name is required.");
        }

        if (baseCurrencyId == Guid.Empty)
        {
            throw new InvalidOperationException("Base currency is required.");
        }
    }
}
