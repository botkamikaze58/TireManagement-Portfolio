using AutoMapper;
using TireManagement.BLL.VModels.Currency;
using TireManagement.DAL.Entities.MasterData;

namespace TireManagement.BLL.Mapper;

public class CurrencyExchangeRateProfile : Profile
{
    public CurrencyExchangeRateProfile()
    {
        CreateMap<CurrencyExchangeRate, CurrencyExchangeRateDto>()
            .ForMember(destination => destination.CurrencyCode,
                options => options.MapFrom(source => source.Currency.Code))
            .ForMember(destination => destination.CurrencyNameEn,
                options => options.MapFrom(source => source.Currency.NameEn));

        CreateMap<CurrencyExchangeRateCreateDto, CurrencyExchangeRateDetails>()
            .ForMember(destination => destination.RateDate,
                options => options.MapFrom(source => source.RateDate.Date));

        CreateMap<CurrencyExchangeRateUpdateDto, CurrencyExchangeRateDetails>()
            .ForMember(destination => destination.RateDate,
                options => options.MapFrom(source => source.RateDate.Date));
    }
}
