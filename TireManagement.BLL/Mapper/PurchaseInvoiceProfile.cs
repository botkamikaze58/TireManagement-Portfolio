using AutoMapper;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.DAL.Entities.Purchasing;

namespace TireManagement.BLL.Mapper;

public class PurchaseInvoiceProfile : Profile
{
    public PurchaseInvoiceProfile()
    {
        CreateMap<PurchaseInvoice, PurchaseInvoiceDto>()
            .ForMember(d => d.ShipperName, o => o.MapFrom(s => s.Shipper == null ? null : s.Shipper.Name))
            .ForMember(d => d.ShipperContactPerson, o => o.MapFrom(s => s.Shipper == null ? null : s.Shipper.ContactPerson))
            .ForMember(d => d.ShipperPhone, o => o.MapFrom(s => s.Shipper == null ? null : s.Shipper.Phone))
            .ForMember(d => d.ShipperEmail, o => o.MapFrom(s => s.Shipper == null ? null : s.Shipper.Email))
            .ForMember(d => d.ShipperAddress, o => o.MapFrom(s => s.Shipper == null ? null : s.Shipper.Address))
            .ForMember(destination => destination.CompanyName,
                options => options.MapFrom(source => source.Company.NameEn))
            .ForMember(destination => destination.WarehouseName,
                options => options.MapFrom(source => source.Warehouse.NameEn))
            .ForMember(destination => destination.SupplierName,
                options => options.MapFrom(source => source.Supplier.NameEn))
            .ForMember(destination => destination.SupplierAddress,
                options => options.MapFrom(source => source.Supplier.AddressEn))
            .ForMember(destination => destination.SupplierPhone,
                options => options.MapFrom(source => source.Supplier.Phone))
            .ForMember(destination => destination.SupplierEmail,
                options => options.MapFrom(source => source.Supplier.Email))
            .ForMember(destination => destination.SupplierTaxNumber,
                options => options.MapFrom(source => source.Supplier.TaxNumber))
            .ForMember(destination => destination.CurrencyCode,
                options => options.MapFrom(source => source.Currency.Code));

        CreateMap<PurchaseInvoiceDetail, PurchaseInvoiceDetailDto>()
            .ForMember(destination => destination.ProductCode,
                options => options.MapFrom(source => source.Product.Code))
            .ForMember(destination => destination.ProductNameEn,
                options => options.MapFrom(source => source.Product.NameEn))
            .ForMember(destination => destination.ProductNameAr,
                options => options.MapFrom(source => source.Product.NameAr));

        CreateMap<PurchaseInvoiceDetailDto, PurchaseInvoiceDetail>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.ReceivedQuantity, o => o.Ignore());

        CreateMap<PurchaseInvoiceCreateDto, PurchaseInvoiceDraftDetails>();

        CreateMap<PurchaseInvoiceUpdateDto, PurchaseInvoiceDraftDetails>();

        CreateMap<PurchaseInvoiceDto, PurchaseInvoiceUpdateDto>();
    }
}
