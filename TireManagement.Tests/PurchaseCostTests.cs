using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Implementation;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Interfaces;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class PurchaseCostTests
{
    private sealed class CurrentUser : ICurrentUserService { public string? UserId => "test-user"; }

    [Fact]
    public async Task LatestCostUsesLatestPostedPurchaseOnly()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ApplicationDbContext(options, new CurrentUser());
        var productId = Guid.NewGuid();
        var oldInvoice = new PurchaseInvoice { InvoiceDate = new DateTime(2025, 1, 1), Status = PurchaseInvoiceStatus.Posted };
        var latestInvoice = new PurchaseInvoice { InvoiceDate = new DateTime(2025, 2, 1), Status = PurchaseInvoiceStatus.Posted };
        var draft = new PurchaseInvoice { InvoiceDate = new DateTime(2025, 3, 1), Status = PurchaseInvoiceStatus.Draft };
        context.PurchaseInvoiceDetails.AddRange(
            new PurchaseInvoiceDetail { ProductId = productId, UnitCost = 10, PurchaseInvoice = oldInvoice },
            new PurchaseInvoiceDetail { ProductId = productId, UnitCost = 20, PurchaseInvoice = latestInvoice },
            new PurchaseInvoiceDetail { ProductId = productId, UnitCost = 99, PurchaseInvoice = draft });
        await context.SaveChangesAsync();
        var service = new PurchaseInvoiceService(new UnitOfWork(context), null!, null!, null!);
        var costs = await service.GetLatestPurchaseCostsAsync(new[] { productId, Guid.NewGuid() });
        Assert.Equal(20, costs[productId]);
        Assert.Single(costs);
        Assert.Empty(await service.GetLatestPurchaseCostsAsync(Array.Empty<Guid>()));
    }
}
