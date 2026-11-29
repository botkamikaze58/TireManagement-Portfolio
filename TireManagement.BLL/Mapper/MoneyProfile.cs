using AutoMapper;
using TireManagement.BLL.VModels.Finance;

namespace TireManagement.BLL.Mapper;

public class MoneyProfile : Profile
{
    public MoneyProfile()
    {
        CreateMap<TransactionDto, MoneyDto>()
            .ForMember(destination => destination.ReversalTransactionId, options => options.Ignore())
            .ForMember(destination => destination.Notes, options => options.MapFrom(source => source.Description))
            .ForMember(destination => destination.Amount, options => options.MapFrom(source => source.TotalDebit))
            .ForMember(destination => destination.Action, options => options.Ignore())
            .ForMember(destination => destination.FromAccountId, options => options.Ignore())
            .ForMember(destination => destination.FromAccountName, options => options.Ignore())
            .ForMember(destination => destination.ToAccountId, options => options.Ignore())
            .ForMember(destination => destination.ToAccountName, options => options.Ignore())
            .ForMember(destination => destination.Reason, options => options.Ignore());
        CreateMap<MoneyDto, UpdateMoneyDto>();
    }
}
