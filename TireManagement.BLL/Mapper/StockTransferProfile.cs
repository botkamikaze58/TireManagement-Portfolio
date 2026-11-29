using AutoMapper;
using TireManagement.BLL.VModels.Inventory;
using TireManagement.DAL.Entities.Inventory;
namespace TireManagement.BLL.Mapper;
public class StockTransferProfile : Profile
{
    public StockTransferProfile()
    {
        CreateMap<CreateStockTransferDto, StockTransferDraftDetails>()
            .ForMember(d => d.TransferNumber, o => o.Ignore());
        CreateMap<StockTransferDetailDto, StockTransferDetail>()
            .ForMember(d => d.UnitCost, o => o.Ignore());
        CreateMap<StockTransfer, StockTransferDto>()
            .ForMember(d => d.FromWarehouseName, o => o.MapFrom(s => s.FromWarehouse.NameEn))
            .ForMember(d => d.ToWarehouseName, o => o.MapFrom(s => s.ToWarehouse.NameEn));
        CreateMap<StockTransferDetail, StockTransferDetailDto>()
            .ForMember(d => d.ProductCode, o => o.MapFrom(s => s.Product.Code))
            .ForMember(d => d.ProductNameEn, o => o.MapFrom(s => s.Product.NameEn))
            .ForMember(d => d.ProductNameAr, o => o.MapFrom(s => s.Product.NameAr))
            .ForMember(d => d.AvailableQuantity, o => o.Ignore());
    }
}
