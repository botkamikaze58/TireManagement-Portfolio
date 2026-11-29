using AutoMapper;
using TireManagement.BLL.VModels.Brands;
using TireManagement.DAL.Entities;

namespace TireManagement.BLL.Mapper;

public class BrandProfile : Profile
{
    public BrandProfile()
    {
        CreateMap<Brand, BrandDto>();
        CreateMap<BrandDto, UpdateBrandDto>();
    }
}
