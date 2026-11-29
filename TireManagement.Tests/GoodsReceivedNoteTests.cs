using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class GoodsReceivedNoteTests
{
    [Fact]
    public async Task PostingRecordsSupplierBalanceButOnlyConfirmedReceiptsAddStock()
    {
        using var fixture = new Fixture();
        var invoice = await fixture.CreateInvoiceAsync();
        Assert.Empty(await fixture.Context.WarehouseStocks.ToListAsync());
        Assert.Empty(await fixture.Context.StockTransactions.ToListAsync());
        await fixture.Purchases.PostAsync(invoice.Id);
        Assert.Empty(await fixture.Context.WarehouseStocks.ToListAsync());
        Assert.Single(await fixture.Unit.SupplierTransactions.GetAllAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Purchases.PostAsync(invoice.Id));

        var draft = fixture.Receipt(invoice, 3, 1);
        var id = await fixture.Receipts.CreateAsync(draft);
        var note = (await fixture.Receipts.GetByIdAsync(id))!;
        Assert.Equal("Supplier", note.SupplierName);
        Assert.Equal(GoodsReceivedNoteStatus.Draft, note.Status);
        Assert.Empty(await fixture.Context.WarehouseStocks.ToListAsync());

        var edit = fixture.Mapper.Map<GoodsReceivedNoteUpdateDto>(note);
        edit.Lines.Single(line => line.PurchaseInvoiceDetailId == invoice.Details.First().Id).Quantity = 4;
        await fixture.Receipts.UpdateAsync(edit);
        // A second draft can be saved, but must be rechecked against later receipts at confirmation.
        var staleId = await fixture.Receipts.CreateAsync(fixture.Receipt(invoice, 7, 0));
        await fixture.Receipts.ConfirmAsync(id);
        var stock = Assert.Single(await fixture.Context.WarehouseStocks.ToListAsync());
        Assert.Equal(5, stock.Quantity);
        Assert.Equal(120, stock.AverageCost);
        Assert.Equal(4, invoice.Details.First().ReceivedQuantity);
        Assert.Equal(1, invoice.Details.Last().ReceivedQuantity);
        Assert.Equal(2, await fixture.Context.StockTransactions.CountAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.ConfirmAsync(id));
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.UpdateAsync(edit));
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.DeleteAsync(id));
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.ConfirmAsync(staleId));
        Assert.Equal(5, stock.Quantity);
        await fixture.Receipts.DeleteAsync(staleId);

        var remaining = fixture.Receipt(invoice, 6, 3);
        remaining.WarehouseId = fixture.SubWarehouse.Id;
        var secondId = await fixture.Receipts.CreateAsync(remaining);
        await fixture.Receipts.ConfirmAsync(secondId);
        Assert.Equal(14, await fixture.Context.WarehouseStocks.SumAsync(item => item.Quantity));
        Assert.Equal(9, (await fixture.Context.WarehouseStocks.SingleAsync(item => item.WarehouseId == fixture.SubWarehouse.Id)).Quantity);
        Assert.All(invoice.Details, line => Assert.Equal(line.Quantity, line.ReceivedQuantity));
        Assert.Single(await fixture.Unit.SupplierTransactions.GetAllAsync());
        var movements = await fixture.Context.StockTransactions.ToListAsync();
        Assert.All(movements, movement => Assert.Equal(StockTransactionType.GoodsReceipt, movement.TransactionType));
        Assert.All(movements, movement => Assert.Contains(movement.ReferenceId, new Guid?[] { id, secondId }));
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(fixture.Receipt(invoice, 1, 0)));
    }

    [Fact]
    public async Task ReceiptRejectsDraftInvoicesForeignLinesInvalidDatesAndInvalidQuantities()
    {
        using var fixture = new Fixture();
        var invoice = await fixture.CreateInvoiceAsync();
        var receipt = fixture.Receipt(invoice, 1, 0);
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(receipt));
        await fixture.Purchases.PostAsync(invoice.Id);
        receipt.Lines[0].Quantity = -1;
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(receipt));
        receipt.Lines[0].Quantity = 0;
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(receipt));
        receipt.Lines[0].Quantity = 0.0001m;
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(receipt));
        receipt.Lines[0].Quantity = 1;
        receipt.ReceivedDate = DateTime.Today.AddDays(1);
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(receipt));
        receipt.ReceivedDate = DateTime.Today;
        receipt.Lines[0].PurchaseInvoiceDetailId = Guid.NewGuid();
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(receipt));
        receipt.Lines[0].PurchaseInvoiceDetailId = invoice.Details.First().Id;
        receipt.Lines[1].PurchaseInvoiceDetailId = receipt.Lines[0].PurchaseInvoiceDetailId;
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(receipt));
        receipt.Lines.RemoveAt(1);
        receipt.WarehouseId = Guid.NewGuid();
        await Assert.ThrowsAsync<InvalidOperationException>(() => fixture.Receipts.CreateAsync(receipt));
        receipt.WarehouseId = invoice.WarehouseId;
        var id = await fixture.Receipts.CreateAsync(receipt);
        await fixture.Receipts.DeleteAsync(id);
        Assert.Null(await fixture.Receipts.GetByIdAsync(id));
        Assert.Empty(await fixture.Context.StockTransactions.ToListAsync());
    }

    [Fact]
    public void ReceivedCountersAndReceiptConfirmationHaveConcurrencyProtection()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=MetadataOnly;Integrated Security=true").Options;
        using var context = new ApplicationDbContext(options, null!);
        Assert.True(context.Model.FindEntityType(typeof(PurchaseInvoiceDetail))!.FindProperty(nameof(PurchaseInvoiceDetail.ReceivedQuantity))!.IsConcurrencyToken);
        Assert.True(context.Model.FindEntityType(typeof(GoodsReceivedNote))!.FindProperty(nameof(GoodsReceivedNote.Status))!.IsConcurrencyToken);
        Assert.True(context.Model.FindEntityType(typeof(PurchaseInvoice))!.FindProperty(nameof(PurchaseInvoice.Status))!.IsConcurrencyToken);
    }

    private sealed class Fixture : IDisposable
    {
        public ApplicationDbContext Context { get; }
        public UnitOfWork Unit { get; }
        public IMapper Mapper { get; }
        public PurchaseInvoiceService Purchases { get; }
        public GoodsReceivedNoteService Receipts { get; }
        public Warehouse SubWarehouse { get; }
        private readonly ServiceProvider _provider;
        private readonly PurchaseInvoiceCreateDto _invoice;

        public Fixture()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning)).Options;
            Context = new ApplicationDbContext(options, null!);
            Unit = new UnitOfWork(Context);
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddBLLServices();
            _provider = services.BuildServiceProvider();
            Mapper = _provider.GetRequiredService<IMapper>();
            var inventory = new InventoryService(Unit);
            Purchases = new PurchaseInvoiceService(Unit, Mapper, inventory, new SupplierAccountService(Unit));
            Receipts = new GoodsReceivedNoteService(Unit, Mapper, inventory);
            var company = new Company { NameEn = "Company" };
            var currency = new Currency { Code = "AED", NameEn = "Dirham", IsActive = true };
            var supplier = Unit.Suppliers.CreateSupplier(new SupplierDetails { NameEn = "Supplier", CurrencyId = currency.Id, IsActive = true });
            var warehouse = Unit.Warehouses.CreateWarehouse(new WarehouseDetails { Code = "MAIN", NameEn = "Main", NameAr = "Main", IsActive = true });
            SubWarehouse = Unit.Warehouses.CreateWarehouse(new WarehouseDetails { Code = "SUB", NameEn = "Sub", NameAr = "Sub", ParentWarehouseId = warehouse.Id, IsActive = true });
            var category = Category.Create("CAT", "Category", "Category", null, true);
            var productUnit = new Unit { Code = "PCS", NameEn = "Piece", NameAr = "Piece", IsActive = true };
            var product = Product.Create("P1", "Tyre", category.Id, null, productUnit.Id, true);
            Context.AddRange(company, currency, supplier, warehouse, SubWarehouse, category, productUnit, product);
            Context.SaveChanges();
            _invoice = new PurchaseInvoiceCreateDto
            {
                InvoiceNumber = "GRN-TEST", CompanyId = company.Id, SupplierId = supplier.Id,
                CurrencyId = currency.Id, WarehouseId = warehouse.Id,
                Details = new()
                {
                    new() { ProductId = product.Id, Quantity = 10, UnitCost = 100, ReceivedQuantity = 999 },
                    new() { ProductId = product.Id, Quantity = 4, UnitCost = 200 }
                }
            };
        }

        public async Task<PurchaseInvoice> CreateInvoiceAsync()
        {
            var id = await Purchases.CreateDraftAsync(_invoice);
            var invoice = (await Unit.PurchaseInvoices.GetWithDetailsAsync(id))!;
            Assert.All(invoice.Details, line => Assert.Equal(0, line.ReceivedQuantity));
            return invoice;
        }

        public GoodsReceivedNoteCreateDto Receipt(PurchaseInvoice invoice, decimal first, decimal second) => new()
        {
            PurchaseInvoiceId = invoice.Id, WarehouseId = invoice.WarehouseId, ReceivedBy = "Warehouse receiver",
            Lines = new()
            {
                new() { PurchaseInvoiceDetailId = invoice.Details.First().Id, Quantity = first },
                new() { PurchaseInvoiceDetailId = invoice.Details.Last().Id, Quantity = second }
            }
        };

        public void Dispose()
        {
            Context.Dispose();
            _provider.Dispose();
        }
    }
}
