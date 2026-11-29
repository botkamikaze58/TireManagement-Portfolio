using AutoMapper;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.DAL.Entities.Purchasing;

namespace TireManagement.BLL.Mapper;

public class GoodsReceivedNoteProfile : Profile
{
    public GoodsReceivedNoteProfile()
    {
        CreateMap<GoodsReceivedNoteCreateDto, GoodsReceivedNoteDetails>();
        CreateMap<GoodsReceivedNoteUpdateDto, GoodsReceivedNoteDetails>();
        CreateMap<GoodsReceivedNoteLineCreateDto, GoodsReceivedNoteLine>();
        CreateMap<GoodsReceivedNote, GoodsReceivedNoteDto>()
            .ForMember(d => d.InvoiceNumber, o => o.MapFrom(s => s.PurchaseInvoice.InvoiceNumber))
            .ForMember(d => d.SupplierName, o => o.MapFrom(s => s.PurchaseInvoice.Supplier.NameEn))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse.NameEn));
        CreateMap<GoodsReceivedNoteLine, GoodsReceivedNoteLineDto>()
            .ForMember(d => d.ProductCode, o => o.MapFrom(s => s.PurchaseInvoiceDetail.Product.Code))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.PurchaseInvoiceDetail.Product.NameEn));
        CreateMap<GoodsReceivedNoteDto, GoodsReceivedNoteUpdateDto>();
        CreateMap<GoodsReceivedNoteLineDto, GoodsReceivedNoteLineCreateDto>();
    }
}
