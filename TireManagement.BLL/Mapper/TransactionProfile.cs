using AutoMapper;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.Mapper;

public class TransactionProfile : Profile
{
    public TransactionProfile()
    {
        CreateMap<CreateTransactionDto, TransactionDetails>();
        CreateMap<CreateTransactionDto, UpdateTransactionDto>()
            .ForMember(destination => destination.Id, options => options.Ignore());
        CreateMap<UpdateTransactionDto, TransactionDetails>();
        CreateMap<TransactionLineInputDto, TransactionLineDetails>();
        CreateMap<Transaction, TransactionDetails>();
        CreateMap<TransactionLine, TransactionLineDetails>();
        CreateMap<Transaction, TransactionDto>()
            .ForMember(destination => destination.CustomerName,
                options => options.MapFrom(source => source.Customer == null ? null : source.Customer.NameEn))
            .ForMember(destination => destination.SupplierName,
                options => options.MapFrom(source => source.Supplier == null ? null : source.Supplier.NameEn))
            .ForMember(destination => destination.InvoiceNumber,
                options => options.MapFrom(source => source.SalesInvoice != null ? source.SalesInvoice.InvoiceNumber
                    : source.PurchaseInvoice != null ? source.PurchaseInvoice.InvoiceNumber : null))
            .ForMember(destination => destination.CurrencyCode,
                options => options.MapFrom(source => source.Currency.Code))
            .ForMember(destination => destination.TotalDebit,
                options => options.MapFrom(source => source.Lines.Sum(line => line.Debit)))
            .ForMember(destination => destination.TotalCredit,
                options => options.MapFrom(source => source.Lines.Sum(line => line.Credit)));
        CreateMap<TransactionLine, TransactionLineDto>()
            .ForMember(destination => destination.CashBankAccountId,
                options => options.MapFrom(source => source.Account.CashBankAccountId))
            .ForMember(destination => destination.CashBankAccountName,
                options => options.MapFrom(source => source.Account.CashBankAccount == null ? null : source.Account.CashBankAccount.Name))
            .ForMember(destination => destination.AccountType,
                options => options.MapFrom(source => source.Account.AccountType))
            .ForMember(destination => destination.AccountCode,
                options => options.MapFrom(source => source.Account.Code))
            .ForMember(destination => destination.AccountName,
                options => options.MapFrom(source => source.Account.Name));
        CreateMap<TransactionDto, UpdateTransactionDto>();
        CreateMap<TransactionLineDto, TransactionLineInputDto>();
    }
}
