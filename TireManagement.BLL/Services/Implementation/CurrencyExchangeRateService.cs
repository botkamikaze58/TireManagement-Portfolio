using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Currency;
using TireManagement.DAL.Entities.MasterData;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class CurrencyExchangeRateService : ICurrencyExchangeRateService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CurrencyExchangeRateService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CurrencyExchangeRateDto>> GetAllExchangeRatesAsync()
    {
        var activeExchangeRatesQuery = _unitOfWork.CurrencyExchangeRates
            .GetQueryable()
            .Where(exchangeRate => exchangeRate.IsActive)
            .OrderByDescending(exchangeRate => exchangeRate.RateDate)
            .ThenBy(exchangeRate => exchangeRate.Currency.Code);

        return await activeExchangeRatesQuery
            .ProjectTo<CurrencyExchangeRateDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<CurrencyExchangeRateDto?> GetExchangeRateByIdAsync(Guid exchangeRateId)
    {
        var matchingExchangeRateQuery = _unitOfWork.CurrencyExchangeRates
            .GetQueryable()
            .Where(exchangeRate => exchangeRate.Id == exchangeRateId && exchangeRate.IsActive);

        return await matchingExchangeRateQuery
            .ProjectTo<CurrencyExchangeRateDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task CreateExchangeRateAsync(CurrencyExchangeRateCreateDto createDto)
    {
        await EnsureCurrencyIsActiveAsync(createDto.CurrencyId);
        await EnsureExchangeRateDateIsUniqueAsync(
            createDto.CurrencyId,
            createDto.RateDate);

        var exchangeRateDetails = _mapper.Map<CurrencyExchangeRateDetails>(createDto);
        var newExchangeRate = _unitOfWork.CurrencyExchangeRates
            .CreateRate(exchangeRateDetails);

        await _unitOfWork.CurrencyExchangeRates.AddAsync(newExchangeRate);
        await _unitOfWork.SaveAsync();
    }

    public async Task UpdateExchangeRateAsync(CurrencyExchangeRateUpdateDto updateDto)
    {
        var exchangeRate = await _unitOfWork.CurrencyExchangeRates
            .GetByIdAsync(updateDto.Id);

        if (exchangeRate == null || !exchangeRate.IsActive)
        {
            throw new InvalidOperationException("Exchange rate not found.");
        }

        await EnsureCurrencyIsActiveAsync(updateDto.CurrencyId);
        await EnsureExchangeRateDateIsUniqueAsync(
            updateDto.CurrencyId,
            updateDto.RateDate,
            updateDto.Id);

        var exchangeRateDetails = _mapper.Map<CurrencyExchangeRateDetails>(updateDto);
        _unitOfWork.CurrencyExchangeRates.UpdateRate(
            exchangeRate,
            exchangeRateDetails);

        await _unitOfWork.SaveAsync();
    }

    public async Task DeleteExchangeRateAsync(Guid exchangeRateId)
    {
        var exchangeRate = await _unitOfWork.CurrencyExchangeRates
            .GetByIdAsync(exchangeRateId);

        if (exchangeRate == null || !exchangeRate.IsActive)
        {
            throw new InvalidOperationException("Exchange rate not found.");
        }

        _unitOfWork.CurrencyExchangeRates.DeleteRate(exchangeRate);
        await _unitOfWork.SaveAsync();
    }

    public async Task<decimal?> GetRateForCurrencyOnDateAsync(
        Guid currencyId,
        DateTime requestedDate)
    {
        var rateLookupDate = requestedDate.Date;

        return await _unitOfWork.CurrencyExchangeRates
            .GetQueryable()
            .Where(exchangeRate =>
                exchangeRate.CurrencyId == currencyId &&
                exchangeRate.RateDate <= rateLookupDate &&
                exchangeRate.IsActive)
            .OrderByDescending(exchangeRate => exchangeRate.RateDate)
            .Select(exchangeRate => (decimal?)exchangeRate.Rate)
            .FirstOrDefaultAsync();
    }

    private async Task EnsureCurrencyIsActiveAsync(Guid currencyId)
    {
        if (currencyId == Guid.Empty)
        {
            throw new InvalidOperationException("Currency is required.");
        }

        var selectedCurrency = await _unitOfWork.Currencies.GetByIdAsync(currencyId);
        if (selectedCurrency == null || !selectedCurrency.IsActive)
        {
            throw new InvalidOperationException("Currency not found or inactive.");
        }
    }

    private async Task EnsureExchangeRateDateIsUniqueAsync(
        Guid currencyId,
        DateTime rateDate,
        Guid? exchangeRateIdToIgnore = null)
    {
        if (rateDate == default)
        {
            throw new InvalidOperationException("Rate date is required.");
        }

        var dateToCheck = rateDate.Date;
        var matchingExchangeRateExists = await _unitOfWork.CurrencyExchangeRates
            .ExistsAsync(exchangeRate =>
                exchangeRate.CurrencyId == currencyId &&
                exchangeRate.RateDate.Date == dateToCheck &&
                exchangeRate.IsActive &&
                (!exchangeRateIdToIgnore.HasValue ||
                 exchangeRate.Id != exchangeRateIdToIgnore.Value));

        if (matchingExchangeRateExists)
        {
            throw new InvalidOperationException(
                "An exchange rate already exists for this currency and date.");
        }
    }
}
