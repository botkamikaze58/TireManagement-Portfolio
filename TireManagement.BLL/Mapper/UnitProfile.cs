using AutoMapper;
using TireManagement.BLL.VModels.Units;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Units;

namespace TireManagement.BLL.Mapper;

public class UnitProfile : Profile
{
    public UnitProfile()
    {
        CreateMap<Unit, UnitDto>();
        CreateMap<CreateUnitDto, UnitDetails>()
            .ForMember(destination => destination.Code,
                options => options.MapFrom(source => source.Code.Trim()));

        CreateMap<UpdateUnitDto, UnitDetails>()
            .ForMember(destination => destination.Code,
                options => options.MapFrom(source => source.Code.Trim()));
    }
}
