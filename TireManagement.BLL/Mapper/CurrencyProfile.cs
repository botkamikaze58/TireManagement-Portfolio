using AutoMapper;
using TireManagement.BLL.VModels.Currency;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Currencies;

namespace TireManagement.BLL.Mapper;

public class CurrencyProfile : Profile
{
    public CurrencyProfile()
    {
        CreateMap<Currency, CurrencyDto>();
        CreateMap<CurrencyCreateDto, CurrencyDetails>();
        CreateMap<CurrencyUpdateDto, CurrencyDetails>();
    }
}
