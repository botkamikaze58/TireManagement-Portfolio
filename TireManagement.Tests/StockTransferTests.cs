using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Inventory;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Repos.Implementation;
namespace TireManagement.Tests;
public class StockTransferTests
{
    [Fact]
    public async Task PostingMovesStockOnceAtSourceCostAndRecordsBothMovements()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning)).Options;
        await using var context = new ApplicationDbContext(options, null!);
        var unit = new UnitOfWork(context);
        var source = unit.Warehouses.CreateWarehouse(new WarehouseDetails { Code = "MAIN", NameEn = "Main", NameAr = "Main", IsActive = true });
        var target = unit.Warehouses.CreateWarehouse(new WarehouseDetails { Code = "SUB", NameEn = "Sub", NameAr = "Sub", IsActive = true, ParentWarehouseId = source.Id });
        var category = Category.Create("CAT", "Category", "Category", null, true);
        var productUnit = new Unit { Code = "PCS", NameEn = "Piece", NameAr = "Piece", IsActive = true };
        var product = Product.Create("P1", "Tyre", category.Id, null, productUnit.Id, true);
        var sourceStock = new WarehouseStock { WarehouseId = source.Id, ProductId = product.Id, Quantity = 10, ReservedQuantity = 2, AverageCost = 100 };
        var targetStock = new WarehouseStock { WarehouseId = target.Id, ProductId = product.Id, Quantity = 2, AverageCost = 200 };
        context.AddRange(source, target, category, productUnit, product, sourceStock, targetStock);
        await context.SaveChangesAsync();
        var services = new ServiceCollection(); services.AddLogging(); services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var inventory = new InventoryService(unit);
        var service = new StockTransferService(unit, inventory, provider.GetRequiredService<IMapper>());
        var draft = new CreateStockTransferDto
        {
            FromWarehouseId = source.Id, ToWarehouseId = target.Id,
            Details = new() { new() { ProductId = product.Id, Quantity = 3, UnitCost = 9999 } }
        };
        await service.CreateAsync(draft);
        Assert.Equal(10, sourceStock.Quantity);
        var transfer = Assert.Single(await service.GetAllAsync());
        Assert.Equal("Main", transfer.FromWarehouseName);
        // Posting must use the latest source cost, never a client-provided cost.
        sourceStock.AverageCost = 120;
        await context.SaveChangesAsync();
        await service.PostAsync(transfer.Id);
        Assert.Equal(7, sourceStock.Quantity);
        Assert.Equal(5, sourceStock.AvailableQuantity);
        Assert.Equal(5, targetStock.Quantity);
        Assert.Equal(152, targetStock.AverageCost);
        Assert.Equal(12, sourceStock.Quantity + targetStock.Quantity);
        Assert.Equal(StockTransferStatus.Posted, (await service.GetByIdAsync(transfer.Id))!.Status);
        var movements = await context.StockTransactions.ToListAsync();
        Assert.Equal(2, movements.Count);
        Assert.Equal(0, movements.Sum(x => x.Quantity));
        Assert.All(movements, x => Assert.Equal(transfer.Id, x.ReferenceId));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PostAsync(transfer.Id));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelAsync(transfer.Id));
        draft.Details[0].Quantity = 6;
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(draft));
        draft.Details[0].Quantity = 1;
        await service.CreateAsync(draft);
        var cancelled = (await service.GetAllAsync()).Single(x => x.Status == StockTransferStatus.Draft);
        await service.CancelAsync(cancelled.Id);
        Assert.Equal(7, sourceStock.Quantity);
        Assert.Equal(5, targetStock.Quantity);
        draft.ToWarehouseId = source.Id;
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(draft));
    }

    [Fact]
    public void StockAndTransferUpdatesCheckOriginalValues()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer("Server=localhost;Database=MetadataOnly;Integrated Security=true").Options;
        using var context = new ApplicationDbContext(options, null!);
        Assert.True(context.Model.FindEntityType(typeof(WarehouseStock))!.FindProperty(nameof(WarehouseStock.Quantity))!.IsConcurrencyToken);
        Assert.True(context.Model.FindEntityType(typeof(StockTransfer))!.FindProperty(nameof(StockTransfer.Status))!.IsConcurrencyToken);
    }
}
