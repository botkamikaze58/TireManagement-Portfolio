using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class PurchaseInvoiceUpdateTests
{
    [Fact]
    public void UpdatingDraftMarksReplacementLinesForInsert()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=TrackingOnly;Integrated Security=true;TrustServerCertificate=true")
            .Options;
        using var context = new ApplicationDbContext(options, null!);
        var oldLine = new PurchaseInvoiceDetail { Quantity = 1, UnitCost = 10, Total = 10 };
        var invoice = new PurchaseInvoice
        {
            InvoiceNumber = "MANUAL-1",
            Status = PurchaseInvoiceStatus.Draft,
            Details = new List<PurchaseInvoiceDetail> { oldLine }
        };
        context.Attach(invoice);

        var newLine = new PurchaseInvoiceDetail { Quantity = 2, UnitCost = 10, Total = 20 };
        var details = new PurchaseInvoiceDraftDetails
        {
            InvoiceNumber = "MANUAL-2",
            InvoiceDate = DateTime.Today,
            CompanyId = Guid.NewGuid(),
            SupplierId = Guid.NewGuid(),
            WarehouseId = Guid.NewGuid(),
            CurrencyId = Guid.NewGuid(),
            Details = new List<PurchaseInvoiceDetail> { newLine }
        };

        new PurchaseInvoiceRepo(context).UpdateDraft(invoice, details);
        context.ChangeTracker.DetectChanges();

        Assert.Equal(EntityState.Added, context.Entry(newLine).State);
        Assert.Equal(EntityState.Deleted, context.Entry(oldLine).State);
        Assert.Equal(EntityState.Modified, context.Entry(invoice).State);
        Assert.Equal("MANUAL-2", invoice.InvoiceNumber);
        Assert.Equal(20, invoice.GrandTotal);
    }
}
