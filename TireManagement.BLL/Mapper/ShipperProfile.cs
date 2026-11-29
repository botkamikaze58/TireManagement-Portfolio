using AutoMapper;
using TireManagement.BLL.VModels.Shippers;
using TireManagement.DAL.Entities.Shipping;
namespace TireManagement.BLL.Mapper;
public class ShipperProfile : Profile
{
    public ShipperProfile()
    {
        CreateMap<Shipper, ShipperDto>();
        CreateMap<ShipperDto, UpdateShipperDto>();
        CreateMap<CreateShipperDto, ShipperDetails>();
        CreateMap<UpdateShipperDto, ShipperDetails>();
    }
}
