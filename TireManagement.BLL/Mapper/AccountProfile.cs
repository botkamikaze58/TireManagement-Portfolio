using AutoMapper;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.Mapper;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<CreateAccountDto, AccountDetails>()
            .ForMember(destination => destination.CashBankAccountId, options => options.Ignore());
        CreateMap<UpdateAccountDto, AccountDetails>()
            .ForMember(destination => destination.CashBankAccountId, options => options.Ignore());
        CreateMap<Account, AccountDto>();
        CreateMap<AccountDto, UpdateAccountDto>();
        CreateMap<Account, AccountDetails>();
    }
}
