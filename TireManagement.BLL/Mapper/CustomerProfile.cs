using AutoMapper;
using TireManagement.BLL.VModels.Customers;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Customers;

namespace TireManagement.BLL.Mapper;

public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<Customer, CustomerDto>()
            .ForMember(
                destination => destination.CurrentBalance,
                options => options.MapFrom(source =>
                    source.Transactions
                        .Where(transaction => !transaction.IsDeleted)
                        .Sum(transaction => transaction.Debit - transaction.Credit)));

        CreateMap<CreateCustomerDto, CustomerDetails>();
        CreateMap<UpdateCustomerDto, CustomerDetails>();
    }
}
