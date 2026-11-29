using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class SupplierService : ISupplierService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public SupplierService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SupplierDto>> GetAllAsync()
    {
        var supplierQuery = _unit.Suppliers
            .GetQueryable()
            .Where(supplier => !supplier.IsDeleted)
            .OrderBy(supplier => supplier.NameEn);

        return await supplierQuery
            .ProjectTo<SupplierDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<SupplierDto?> GetByIdAsync(Guid id)
    {
        var supplierQuery = _unit.Suppliers
            .GetQueryable()
            .Where(supplier => supplier.Id == id && !supplier.IsDeleted);

        return await supplierQuery
            .ProjectTo<SupplierDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(SupplierCreateDto model)
    {
        Validate(model);
        await EnsureCurrencyIsActiveAsync(model.CurrencyId);

        var supplierDetails = _mapper.Map<SupplierDetails>(model);
        var supplier = _unit.Suppliers.CreateSupplier(supplierDetails);

        await _unit.Suppliers.AddAsync(supplier);
        await _unit.SaveAsync();
    }

    public async Task UpdateAsync(SupplierUpdateDto model)
    {
        Validate(model);

        var supplier = await _unit.Suppliers.GetByIdAsync(model.Id);

        if (supplier == null || supplier.IsDeleted)
        {
            throw new InvalidOperationException("Supplier not found.");
        }

        await EnsureCurrencyIsActiveAsync(model.CurrencyId);

        var supplierDetails = _mapper.Map<SupplierDetails>(model);
        _unit.Suppliers.UpdateSupplier(supplier, supplierDetails);

        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var supplier = await _unit.Suppliers.GetByIdAsync(id);

        if (supplier == null || supplier.IsDeleted)
        {
            throw new InvalidOperationException("Supplier not found.");
        }

        _unit.Suppliers.DeleteSupplier(supplier);
        await _unit.SaveAsync();
    }

    private async Task EnsureCurrencyIsActiveAsync(Guid currencyId)
    {
        var currency = await _unit.Currencies
            .GetByIdAsync(currencyId);

        if (currency is null || !currency.IsActive)
        {
            throw new InvalidOperationException("Currency not found or inactive.");
        }
    }

    private static void Validate(SupplierCreateDto model)
    {
        Validate(
            model.NameEn,
            model.CurrencyId,
            model.CreditLimit,
            model.PaymentTermsDays);
    }

    private static void Validate(SupplierUpdateDto model)
    {
        Validate(
            model.NameEn,
            model.CurrencyId,
            model.CreditLimit,
            model.PaymentTermsDays);
    }

    private static void Validate(
        string nameEn,
        Guid currencyId,
        decimal creditLimit,
        int paymentTermsDays)
    {
        if (string.IsNullOrWhiteSpace(nameEn))
        {
            throw new InvalidOperationException("English supplier name is required.");
        }

        if (currencyId == Guid.Empty)
        {
            throw new InvalidOperationException("Currency is required.");
        }

        if (creditLimit < 0)
        {
            throw new InvalidOperationException("Credit limit cannot be negative.");
        }

        if (paymentTermsDays < 0)
        {
            throw new InvalidOperationException("Payment terms cannot be negative.");
        }
    }
}
