using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.VModels.Sales;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Sales;
using TireManagement.DAL.Repos.Implementation;
namespace TireManagement.Tests;
public class SalesInvoicePrintTests
{
    [Theory]
    [InlineData(17, 0.01)]
    [InlineData(0, 0)]
    [InlineData(100, 0.06)]
    public void TaxIsRoundedOnceOnInvoiceSubtotal(decimal rate, decimal expectedTax)
    {
        var draft = new SalesInvoiceDraftDetails
        {
            InvoiceNumber = "ROUND", InvoiceDate = DateTime.Today,
            CompanyId = Guid.NewGuid(), CustomerId = Guid.NewGuid(),
            WarehouseId = Guid.NewGuid(), CurrencyId = Guid.NewGuid(), TaxPercent = rate,
            Details = new[]
            {
                new SalesInvoiceDetail { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 0.03m, TaxPercent = 99 },
                new SalesInvoiceDetail { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 0.03m, TaxPercent = 99 }
            }
        };
        var invoice = new SalesInvoice();
        invoice.CreateDraft(draft);
        Assert.Equal(0.06m, invoice.SubTotal);
        Assert.Equal(expectedTax, invoice.TaxAmount);
        Assert.Equal(0.06m + expectedTax, invoice.GrandTotal);
        Assert.All(invoice.Details, line =>
        {
            Assert.Equal(0, line.TaxAmount);
            Assert.Equal(0, line.TaxPercent);
            Assert.Equal(0.03m, line.Total);
        });
        draft.TaxPercent = -1;
        Assert.Throws<InvalidOperationException>(() => invoice.UpdateDraft(draft));
        draft.TaxPercent = 101;
        Assert.Throws<InvalidOperationException>(() => invoice.UpdateDraft(draft));
    }

    [Fact]
    public void ReferenceTotalsAndWarrantySurviveCreateMapAndEdit()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();
        var create = new SalesInvoiceCreateDto
        {
            CompanyId = Guid.NewGuid(), CustomerId = Guid.NewGuid(),
            CurrencyId = Guid.NewGuid(),
            TaxPercent = 17,
            WarrantyTerms = "ضمان لمدة عام",
            Details = new()
            {
                new() { ProductId = Guid.NewGuid(), WarehouseId = Guid.NewGuid(), Quantity = 4, UnitPrice = 1100000, Notes = "2025" },
                new() { ProductId = Guid.NewGuid(), WarehouseId = Guid.NewGuid(), Quantity = 4, UnitPrice = 1250000 }
            }
        };
        var draft = mapper.Map<SalesInvoiceDraftDetails>(create);
        draft.InvoiceNumber = "0964";
        var invoice = new SalesInvoice();
        invoice.CreateDraft(draft);
        invoice.Company = new Company { NameEn = "Example", Fax = "123", SecondPhone = "456", BusinessActivity = "Tyres" };
        Assert.Equal(9400000, invoice.SubTotal);
        Assert.Equal(1598000, invoice.TaxAmount);
        Assert.Equal(10998000, invoice.GrandTotal);
        var dto = mapper.Map<SalesInvoiceDto>(invoice);
        Assert.Equal("123", dto.CompanyFax);
        Assert.Equal("456", dto.CompanySecondPhone);
        var edit = mapper.Map<SalesInvoiceUpdateDto>(dto);
        Assert.Equal(create.WarrantyTerms, edit.WarrantyTerms);
        Assert.Equal("2025", edit.Details[0].Notes);
        var updated = mapper.Map<SalesInvoiceDraftDetails>(edit);
        updated.InvoiceNumber = draft.InvoiceNumber;
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=TrackingOnly;Integrated Security=true;TrustServerCertificate=true").Options;
        using var context = new ApplicationDbContext(options, null!);
        context.Attach(invoice);
        var oldLines = invoice.Details.ToArray();
        new SalesInvoiceRepo(context).UpdateDraft(invoice, updated);
        context.ChangeTracker.DetectChanges();
        Assert.All(invoice.Details, line => Assert.Equal(EntityState.Added, context.Entry(line).State));
        Assert.All(oldLines, line => Assert.Equal(EntityState.Deleted, context.Entry(line).State));
        Assert.Equal(10998000, invoice.GrandTotal);
    }
}
