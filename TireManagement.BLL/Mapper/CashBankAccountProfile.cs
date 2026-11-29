using AutoMapper;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.Mapper;

public class CashBankAccountProfile : Profile
{
    public CashBankAccountProfile()
    {
        CreateMap<CreateCashBankAccountDto, CashBankAccountDetails>();
        CreateMap<UpdateCashBankAccountDto, CashBankAccountDetails>();
        CreateMap<CashBankAccount, CashBankAccountDto>()
            .ForMember(destination => destination.Balance, options => options.Ignore())
            .ForMember(destination => destination.CurrencyCode,
                options => options.MapFrom(source => source.Currency.Code))
            .ForMember(destination => destination.WarehouseName,
                options => options.MapFrom(source => source.Warehouse == null ? null : source.Warehouse.NameEn));
        CreateMap<CashBankAccountDto, UpdateCashBankAccountDto>();
    }
}
