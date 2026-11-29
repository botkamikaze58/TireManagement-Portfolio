using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Sales;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class SalesInvoiceWarehouseTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CreateEditAndPostUseEachLinesWarehouseAndAggregateRepeatedProducts(bool proforma)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        await using var context = new ApplicationDbContext(options, null!);
        var unit = new UnitOfWork(context);
        var main = unit.Warehouses.CreateWarehouse(new WarehouseDetails
        {
            Code = "MAIN", NameEn = "Main", NameAr = "Main", IsActive = true
        });
        var sub = unit.Warehouses.CreateWarehouse(new WarehouseDetails
        {
            Code = "SUB", NameEn = "Sub", NameAr = "Sub", IsActive = true, ParentWarehouseId = main.Id
        });
        var company = new Company { NameEn = "Company" };
        var currency = new Currency { Code = "AED", NameEn = "Dirham", IsActive = true };
        var customer = unit.Customers.CreateCustomer(new CustomerDetails
        {
            Code = "C1", NameEn = "Customer", IsActive = true
        });
        var category = Category.Create("CAT", "Category", "Category", null, true);
        var productUnit = new Unit { Code = "PCS", NameEn = "Piece", NameAr = "Piece", IsActive = true };
        var product = Product.Create("P1", "Tyre", category.Id, null, productUnit.Id, true);
        var mainStock = new WarehouseStock
        {
            WarehouseId = main.Id, ProductId = product.Id, Quantity = 10, AverageCost = 100
        };
        var subStock = new WarehouseStock
        {
            WarehouseId = sub.Id, ProductId = product.Id, Quantity = 4, ReservedQuantity = 1, AverageCost = 200
        };
        context.AddRange(main, sub, company, currency, customer, category, productUnit, product, mainStock, subStock);
        await context.SaveChangesAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();
        var service = new SalesInvoiceService(unit, mapper, new InventoryService(unit), new CustomerAccountService(unit));
        var create = new SalesInvoiceCreateDto
        {
            CompanyId = company.Id, CustomerId = customer.Id, CurrencyId = currency.Id,
            TaxPercent = 0,
            Details = new()
            {
                new() { ProductId = product.Id, WarehouseId = main.Id, Quantity = 2, UnitPrice = 300 },
                new() { ProductId = product.Id, WarehouseId = sub.Id, Quantity = 2, UnitPrice = 300 },
                new() { ProductId = product.Id, WarehouseId = sub.Id, Quantity = 2, UnitPrice = 300 }
            }
        };

        // Main has plenty, but the two subwarehouse rows together exceed its available stock.
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
        create.Details[2].Quantity = 1;
        create.Details[2].WarehouseId = null;
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
        create.Details[2].WarehouseId = Guid.Empty;
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
        create.Details[2].WarehouseId = Guid.NewGuid();
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
        create.Details[2].WarehouseId = sub.Id;
        if (proforma)
        {
            mainStock.Quantity = 0;
            subStock.Quantity = 0;
            subStock.ReservedQuantity = 0;
            await context.SaveChangesAsync();
            create.IsProforma = true;
            create.PaidAmount = 1;
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
            create.PaidAmount = 0;
            var originalProduct = create.Details[0].ProductId;
            create.Details[0].ProductId = Guid.NewGuid();
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
            create.Details[0].ProductId = originalProduct;
        }
        var id = await service.CreateAsync(create);
        Assert.Equal(proforma ? 0 : 10, mainStock.Quantity);
        Assert.Equal(proforma ? 0 : 4, subStock.Quantity);
        Assert.Empty(await unit.CustomerTransactions.GetAllAsync());

        var saved = (await service.GetByIdAsync(id))!;
        Assert.Equal(2, saved.Details.Count(line => line.WarehouseId == sub.Id));
        Assert.Contains(saved.Details, line => line.WarehouseName == "Sub");
        var edit = mapper.Map<SalesInvoiceUpdateDto>(saved);
        Assert.Equal(proforma, edit.IsProforma);
        edit.Details.Single(line => line.WarehouseId == main.Id).Quantity = 3;
        await service.UpdateAsync(edit);

        if (proforma)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.PostAsync(id));
            Assert.Empty(await unit.CustomerTransactions.GetAllAsync());
            Assert.Empty(await context.StockTransactions.ToListAsync());
            Assert.Equal(SalesInvoiceStatus.Draft, (await service.GetByIdAsync(id))!.Status);
            edit.IsProforma = false;
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(edit));
            mainStock.Quantity = 10;
            subStock.Quantity = 4;
            await context.SaveChangesAsync();
        }

        // Recheck availability when posting, before any other warehouse is changed.
        subStock.ReservedQuantity = 2;
        await context.SaveChangesAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PostAsync(id));
        Assert.Equal(10, mainStock.Quantity);
        Assert.Empty(await context.StockTransactions.ToListAsync());
        subStock.ReservedQuantity = 1;
        await context.SaveChangesAsync();

        await service.PostAsync(id);
        Assert.False((await service.GetByIdAsync(id))!.IsProforma);
        Assert.Equal(7, mainStock.Quantity);
        Assert.Equal(1, subStock.Quantity);
        var movements = await context.StockTransactions.ToListAsync();
        Assert.Equal(2, movements.Count);
        Assert.Contains(movements, movement => movement.WarehouseId == main.Id && movement.Quantity == -3);
        Assert.Contains(movements, movement => movement.WarehouseId == sub.Id && movement.Quantity == -3);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PostAsync(id));
    }
}
