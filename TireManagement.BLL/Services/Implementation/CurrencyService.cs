using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Currency;
using TireManagement.DAL.Entities.Currencies;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class CurrencyService : ICurrencyService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public CurrencyService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CurrencyDto>> GetAllAsync()
    {
        var currencyQuery = _unit.Currencies
            .GetQueryable()
            .OrderBy(currency => currency.Code);

        return await currencyQuery
            .ProjectTo<CurrencyDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<CurrencyDto?> GetByIdAsync(Guid id)
    {
        var currencyQuery = _unit.Currencies
            .GetQueryable()
            .Where(currency => currency.Id == id);

        return await currencyQuery
            .ProjectTo<CurrencyDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(CurrencyCreateDto model)
    {
        Validate(model);

        var code = NormalizeCode(model.Code);
        var codeAlreadyExists = await _unit.Currencies
            .ExistsAsync(currency => currency.Code == code);

        if (codeAlreadyExists)
        {
            throw new InvalidOperationException("Currency code already exists.");
        }

        var details = _mapper.Map<CurrencyDetails>(model) with { Code = code };
        var currency = _unit.Currencies.CreateCurrency(details);

        await _unit.Currencies.AddAsync(currency);
        await _unit.SaveAsync();
    }

    public async Task UpdateAsync(CurrencyUpdateDto model)
    {
        Validate(model);

        var currency = await _unit.Currencies.GetByIdAsync(model.Id);
        if (currency == null)
        {
            throw new InvalidOperationException("Currency not found.");
        }

        var code = NormalizeCode(model.Code);
        var codeAlreadyExists = await _unit.Currencies
            .ExistsAsync(existingCurrency =>
                existingCurrency.Id != model.Id &&
                existingCurrency.Code == code);

        if (codeAlreadyExists)
        {
            throw new InvalidOperationException("Currency code already exists.");
        }

        var details = _mapper.Map<CurrencyDetails>(model) with { Code = code };
        _unit.Currencies.UpdateCurrency(currency, details);

        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var currency = await _unit.Currencies.GetByIdAsync(id);
        if (currency == null || !currency.IsActive)
        {
            throw new InvalidOperationException("Currency not found.");
        }

        _unit.Currencies.DeleteCurrency(currency);
        await _unit.SaveAsync();
    }

    private static string NormalizeCode(string? code)
    {
        return code?.Trim().ToUpperInvariant() ?? string.Empty;
    }

    private static void Validate(CurrencyCreateDto model)
    {
        Validate(model.Code, model.NameEn, model.DecimalPlaces);
    }

    private static void Validate(CurrencyUpdateDto model)
    {
        Validate(model.Code, model.NameEn, model.DecimalPlaces);
    }

    private static void Validate(string? code, string? nameEn, int decimalPlaces)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidOperationException("Currency code is required.");
        }

        if (string.IsNullOrWhiteSpace(nameEn))
        {
            throw new InvalidOperationException("Currency name is required.");
        }

        if (decimalPlaces < 0 || decimalPlaces > 6)
        {
            throw new InvalidOperationException("Decimal places must be between 0 and 6.");
        }
    }
}
