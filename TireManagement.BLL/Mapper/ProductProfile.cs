using AutoMapper;
using TireManagement.BLL.VModels.Products;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.BLL.Mapper;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryNameAr, o => o.MapFrom(s => s.Category.NameAr))
            .ForMember(d => d.CategoryNameEn, o => o.MapFrom(s => s.Category.NameEn))
            .ForMember(d => d.BrandNameAr, o => o.MapFrom(s => s.Brand == null ? null : s.Brand.NameAr))
            .ForMember(d => d.BrandNameEn, o => o.MapFrom(s => s.Brand == null ? null : s.Brand.NameEn))
            .ForMember(d => d.UnitNameAr, o => o.MapFrom(s => s.Unit.NameAr))
            .ForMember(d => d.UnitNameEn, o => o.MapFrom(s => s.Unit.NameEn));
    }
}
