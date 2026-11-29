using AutoMapper;
using TireManagement.BLL.VModels.Company;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Companies;

namespace TireManagement.BLL.Mapper;

public class CompanyProfile : Profile
{
    public CompanyProfile()
    {
        CreateMap<Company, CompanyDto>()
            .ForMember(
                destination => destination.BaseCurrencyCode,
                options => options.MapFrom(source => source.BaseCurrency.Code))
            .ForMember(
                destination => destination.BaseCurrencyNameEn,
                options => options.MapFrom(source => source.BaseCurrency.NameEn))
            .ForMember(
                destination => destination.IsActive,
                options => options.MapFrom(source => !source.IsDeleted));

        CreateMap<CompanyCreateDto, CompanyDetails>();
        CreateMap<CompanyUpdateDto, CompanyDetails>();
    }
}
