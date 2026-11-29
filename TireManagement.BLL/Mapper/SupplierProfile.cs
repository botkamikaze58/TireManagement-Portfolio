using AutoMapper;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.BLL.Mapper;

public class SupplierProfile : Profile
{
    public SupplierProfile()
    {
        CreateMap<Supplier, SupplierDto>()
            .ForMember(
                destination => destination.CurrencyCode,
                options => options.MapFrom(source => source.Currency.Code));

        CreateMap<SupplierCreateDto, SupplierDetails>();
        CreateMap<SupplierUpdateDto, SupplierDetails>();
    }
}
