using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.BLL.VModels.Warehouses;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.BLL.Mapper
{
    public class WarehouseProfile : Profile
    {
        public WarehouseProfile()
        {
            CreateMap<Warehouse, WarehouseDto>()
                .ForMember(
                    destination => destination.ParentWarehouseName,
                    options => options.MapFrom(source =>
                        source.ParentWarehouse == null
                            ? null
                            : source.ParentWarehouse.NameEn));

            CreateMap<CreateWarehouseDto, WarehouseDetails>();
            CreateMap<UpdateWarehouseDto, WarehouseDetails>();
            CreateMap<WarehouseDto, UpdateWarehouseDto>();

        }
    }
}
