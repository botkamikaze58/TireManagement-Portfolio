using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.BLL.VModels.Shippers;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;
public class PurchaseShippingTests
{
    private static PurchaseInvoiceDraftDetails Draft(decimal? freight = null, decimal? acd = null,
        DateTime? shipping = null, DateTime? arrival = null) => new()
    {
        InvoiceNumber = "SHIP-1", InvoiceDate = DateTime.Today,
        CompanyId = Guid.NewGuid(), SupplierId = Guid.NewGuid(),
        WarehouseId = Guid.NewGuid(), CurrencyId = Guid.NewGuid(),
        FreightCharges = freight, AcdCharges = acd,
        ShippingDate = shipping, EstimatedArrivalDate = arrival,
        Details = new[] { new PurchaseInvoiceDetail { Quantity = 2, UnitCost = 100, Total = 200 } }
    };

    [Fact]
    public void OptionalChargesChangeTotalButNotProductCostsAndCanBeCleared()
    {
        var invoice = new PurchaseInvoice();
        invoice.CreateDraft(Draft(50, 10));
        Assert.Equal(200, invoice.SubTotal);
        Assert.Equal(260, invoice.GrandTotal);
        Assert.Equal(260, invoice.BalanceAmount);
        Assert.Equal(100, invoice.Details.Single().UnitCost);
        invoice.UpdateDraft(Draft());
        Assert.Equal(200, invoice.GrandTotal);
        Assert.Null(invoice.FreightCharges);
        Assert.Null(invoice.AcdCharges);
        invoice.Post();
        Assert.Equal(PurchaseInvoiceStatus.Posted, invoice.Status);
    }

    [Fact]
    public void NegativeChargesAndReversedDatesAreRejected()
    {
        Assert.Throws<InvalidOperationException>(() => new PurchaseInvoice().CreateDraft(Draft(-1)));
        Assert.Throws<InvalidOperationException>(() => new PurchaseInvoice().CreateDraft(Draft(null, -1)));
        Assert.Throws<InvalidOperationException>(() => new PurchaseInvoice().CreateDraft(
            Draft(shipping: DateTime.Today, arrival: DateTime.Today.AddDays(-1))));
    }

    [Fact]
    public async Task ShipperCrudAndInvoiceMappingPreserveShippingDetails()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ApplicationDbContext(options, null!);
        var unit = new UnitOfWork(context);
        var service = new ShipperService(unit, mapper);
        await service.CreateAsync(new CreateShipperDto { Name = "Carrier", Phone = "123", Address = "Port" });
        var shipper = Assert.Single(await service.GetAllAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(new CreateShipperDto { Name = "carrier" }));
        await service.UpdateAsync(new UpdateShipperDto { Id = shipper.Id, Name = "Carrier updated", Email = "mail@example.com" });
        var invoice = new PurchaseInvoice();
        var create = new PurchaseInvoiceCreateDto
        {
            InvoiceNumber = "SHIP-2", CompanyId = Guid.NewGuid(), SupplierId = Guid.NewGuid(),
            WarehouseId = Guid.NewGuid(), CurrencyId = Guid.NewGuid(), ShipperId = shipper.Id,
            FreightCharges = 30, AcdCharges = 5, ShippingDate = DateTime.Today,
            EstimatedArrivalDate = DateTime.Today.AddDays(10),
            Details = new() { new PurchaseInvoiceDetailDto { Quantity = 1, UnitCost = 100, Total = 100 } }
        };
        invoice.CreateDraft(mapper.Map<PurchaseInvoiceDraftDetails>(create));
        invoice.Shipper = await unit.Shippers.GetByIdAsync(shipper.Id);
        context.PurchaseInvoices.Add(invoice);
        await context.SaveChangesAsync();
        var dto = mapper.Map<PurchaseInvoiceDto>(invoice);
        Assert.Equal("Carrier updated", dto.ShipperName);
        Assert.Equal("mail@example.com", dto.ShipperEmail);
        Assert.Equal(135, dto.GrandTotal);
        var edit = mapper.Map<PurchaseInvoiceUpdateDto>(dto);
        Assert.Equal(shipper.Id, edit.ShipperId);
        Assert.Equal(30, edit.FreightCharges);
        Assert.Equal(create.EstimatedArrivalDate, edit.EstimatedArrivalDate);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(shipper.Id));
        invoice.IsDeleted = true;
        await context.SaveChangesAsync();
        await service.DeleteAsync(shipper.Id);
        Assert.Empty(await service.GetAllAsync());
    }
}
