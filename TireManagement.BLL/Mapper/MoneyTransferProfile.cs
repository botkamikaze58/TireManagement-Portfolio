using AutoMapper;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.Mapper;

public class MoneyTransferProfile : Profile
{
    public MoneyTransferProfile()
    {
        // The service selects only balanced two-line cash/bank transfers.
        CreateMap<Transaction, MoneyTransferDto>()
            .ForMember(destination => destination.FromAccountId,
                options => options.MapFrom(source => source.Lines.First(line => line.Credit > 0).Account.CashBankAccountId!.Value))
            .ForMember(destination => destination.FromAccountName,
                options => options.MapFrom(source => source.Lines.First(line => line.Credit > 0).Account.CashBankAccount!.Name))
            .ForMember(destination => destination.ToAccountId,
                options => options.MapFrom(source => source.Lines.First(line => line.Debit > 0).Account.CashBankAccountId!.Value))
            .ForMember(destination => destination.ToAccountName,
                options => options.MapFrom(source => source.Lines.First(line => line.Debit > 0).Account.CashBankAccount!.Name))
            .ForMember(destination => destination.Amount,
                options => options.MapFrom(source => source.Lines.Sum(line => line.Debit)))
            .ForMember(destination => destination.CurrencyCode,
                options => options.MapFrom(source => source.Currency.Code));
        CreateMap<MoneyTransferDto, UpdateMoneyTransferDto>();
    }
}
