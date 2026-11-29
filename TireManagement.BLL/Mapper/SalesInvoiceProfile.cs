using AutoMapper;
using TireManagement.BLL.VModels.Sales;
using TireManagement.DAL.Entities.Sales;

namespace TireManagement.BLL.Mapper;

public class SalesInvoiceProfile : Profile
{
    public SalesInvoiceProfile()
    {
        CreateMap<SalesInvoice, SalesInvoiceDto>()
            .ForMember(d => d.CompanyNameAr, o => o.MapFrom(s => s.Company.NameAr))
            .ForMember(d => d.CompanyAddress, o => o.MapFrom(s => s.Company.AddressEn))
            .ForMember(d => d.CompanyAddressAr, o => o.MapFrom(s => s.Company.AddressAr))
            .ForMember(d => d.CompanyPhone, o => o.MapFrom(s => s.Company.Phone))
            .ForMember(d => d.CompanySecondPhone, o => o.MapFrom(s => s.Company.SecondPhone))
            .ForMember(d => d.CompanyFax, o => o.MapFrom(s => s.Company.Fax))
            .ForMember(d => d.CompanyEmail, o => o.MapFrom(s => s.Company.Email))
            .ForMember(d => d.CompanyTaxNumber, o => o.MapFrom(s => s.Company.TaxNumber))
            .ForMember(d => d.CompanyBusinessActivity, o => o.MapFrom(s => s.Company.BusinessActivity))
            .ForMember(d => d.CustomerAddress, o => o.MapFrom(s => s.Customer.Address))
            .ForMember(d => d.CustomerEmail, o => o.MapFrom(s => s.Customer.Email))
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.Company.NameEn))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse.NameEn))
            .ForMember(d => d.CustomerNameEn, o => o.MapFrom(s => s.Customer.NameEn))
            .ForMember(d => d.CustomerPhone, o => o.MapFrom(s => s.Customer.Phone ?? s.Customer.Mobile))
            .ForMember(d => d.CustomerTaxNumber, o => o.MapFrom(s => s.Customer.TaxNumber))
            .ForMember(d => d.CurrencyCode, o => o.MapFrom(s => s.Currency.Code));
        CreateMap<SalesInvoiceDetail, SalesInvoiceDetailDto>()
            .ForMember(d => d.WarehouseId, o => o.MapFrom(s => s.WarehouseId ?? s.SalesInvoice.WarehouseId))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.NameEn : s.SalesInvoice.Warehouse.NameEn))
            .ForMember(d => d.ProductCode, o => o.MapFrom(s => s.Product.Code))
            .ForMember(d => d.ProductNameEn, o => o.MapFrom(s => s.Product.NameEn))
            .ForMember(d => d.ProductNameAr, o => o.MapFrom(s => s.Product.NameAr))
            .ForMember(d => d.ProductBarcode, o => o.Ignore())
            .ForMember(d => d.TireSize, o => o.Ignore())
            .ForMember(d => d.MinimumSellingPrice, o => o.Ignore());
        CreateMap<SalesInvoiceDetailCreateDto, SalesInvoiceDetail>()
            .ForMember(d => d.TaxPercent, o => o.Ignore())
            .ForMember(d => d.TaxAmount, o => o.Ignore());
        CreateMap<SalesInvoiceDetailDto, SalesInvoiceDetailCreateDto>();
        CreateMap<SalesInvoiceDto, SalesInvoiceUpdateDto>()
            .ForMember(d => d.InvoiceDiscount, o => o.MapFrom(s => s.DiscountAmount));
        CreateMap<SalesInvoiceCreateDto, SalesInvoiceDraftDetails>()
            // Retain the legacy header relationship using the first line's warehouse.
            .ForMember(d => d.WarehouseId, o => o.MapFrom(s => s.Details.Select(line => line.WarehouseId).FirstOrDefault() ?? Guid.Empty))
            .ForMember(d => d.InvoiceNumber, o => o.Ignore());
        CreateMap<SalesInvoiceUpdateDto, SalesInvoiceDraftDetails>()
            .ForMember(d => d.WarehouseId, o => o.MapFrom(s => s.Details.Select(line => line.WarehouseId).FirstOrDefault() ?? Guid.Empty))
            .ForMember(d => d.InvoiceNumber, o => o.Ignore());
    }
}
