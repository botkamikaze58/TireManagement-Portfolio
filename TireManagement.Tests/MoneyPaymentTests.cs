using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Entities.Sales;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class MoneyPaymentTests
{
    [Fact]
    public async Task PartyPaymentsUpdateBankStatementAndInvoiceAtomically()
    {
        var databaseName = "TirePartyPaymentTest_" + Guid.NewGuid().ToString("N");
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer($"Server=(localdb)\\MSSQLLocalDB;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        await using var setup = new ApplicationDbContext(options, null!);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();

        async Task<T> Run<T>(Func<MoneyService, Task<T>> operation)
        {
            await using var context = new ApplicationDbContext(options, null!);
            var unit = new UnitOfWork(context);
            var payments = new MoneyPaymentService(unit, new CustomerAccountService(unit), new SupplierAccountService(unit));
            var transactions = new TransactionService(unit, mapper, payments);
            return await operation(new MoneyService(unit, transactions, mapper));
        }
        async Task Confirm(Guid id)
        {
            await Run(async money => { await money.ConfirmAsync(id); return true; });
        }

        try
        {
            await setup.Database.EnsureCreatedAsync();
            var unit = new UnitOfWork(setup);
            var currency = new Currency { Code = "AED", NameEn = "Dirham" };
            var company = new Company { NameEn = "Company", BaseCurrencyId = currency.Id };
            var warehouse = unit.Warehouses.CreateWarehouse(new WarehouseDetails
            {
                Code = "MAIN", NameEn = "Main", NameAr = "Main", IsActive = true
            });
            var customer = unit.Customers.CreateCustomer(new CustomerDetails
            {
                Code = "CUSTOMER", NameEn = "Customer", IsActive = true
            });
            var supplier = new Supplier { NameEn = "Supplier", CurrencyId = currency.Id, IsActive = true };
            var noDebtSupplier = new Supplier { NameEn = "No debt", CurrencyId = currency.Id, IsActive = true };
            setup.AddRange(currency, company, warehouse, customer, supplier, noDebtSupplier);
            await setup.SaveChangesAsync();
            var sale = new SalesInvoice
            {
                InvoiceNumber = "SALE", CompanyId = company.Id, WarehouseId = warehouse.Id,
                CustomerId = customer.Id, CurrencyId = currency.Id, InvoiceDate = DateTime.Today,
                GrandTotal = 1000, BalanceAmount = 1000, Status = SalesInvoiceStatus.Posted
            };
            var purchase = new PurchaseInvoice
            {
                InvoiceNumber = "PURCHASE", CompanyId = company.Id, WarehouseId = warehouse.Id,
                SupplierId = supplier.Id, CurrencyId = currency.Id, InvoiceDate = DateTime.Today,
                GrandTotal = 1000, BalanceAmount = 1000, Status = PurchaseInvoiceStatus.Posted
            };
            setup.AddRange(sale, purchase);
            var customers = new CustomerAccountService(unit);
            var suppliers = new SupplierAccountService(unit);
            await customers.AddSaleAsync(customer.Id, currency.Id, 1, 1000, sale.Id, sale.InvoiceNumber);
            await suppliers.AddPurchaseAsync(supplier.Id, currency.Id, 1, 1000, purchase.Id, purchase.InvoiceNumber);
            await setup.SaveChangesAsync();
            var banks = new CashBankAccountService(unit, mapper);
            var bankId = await banks.CreateAsync(new CreateCashBankAccountDto
            {
                Code = "BANK", Name = "Bank", BankName = "Bank",
                CurrencyId = currency.Id, AccountType = CashBankAccountType.BankAccount
            });

            async Task Check(decimal bank, decimal customerDebt, decimal supplierDebt)
            {
                await using var context = new ApplicationDbContext(options, null!);
                var checkUnit = new UnitOfWork(context);
                Assert.Equal(bank, (await new CashBankAccountService(checkUnit, mapper).GetByIdAsync(bankId))!.Balance);
                Assert.Equal(customerDebt, await new CustomerAccountService(checkUnit).GetBalanceAsync(customer.Id, currency.Id));
                Assert.Equal(supplierDebt, await new SupplierAccountService(checkUnit).GetBalanceAsync(supplier.Id, currency.Id));
            }

            var receive = new CreateMoneyDto
            {
                Action = MoneyAction.Add, Reason = MoneyReason.CustomerPayment,
                ToAccountId = bankId, CustomerId = customer.Id, SalesInvoiceId = sale.Id,
                Amount = 200, Notes = "Customer receipt"
            };
            var receiveId = await Run(money => money.CreateAsync(receive));
            await Check(0, 1000, 1000);
            var draft = (await Run(money => money.GetByIdAsync(receiveId)))!;
            Assert.Equal(customer.Id, draft.CustomerId);
            Assert.Equal("Customer", draft.CustomerName);
            Assert.Equal("SALE", draft.InvoiceNumber);
            Assert.Equal(MoneyReason.CustomerPayment, draft.Reason);
            var edit = mapper.Map<UpdateMoneyDto>(draft);
            edit.Notes = "Edited receipt";
            await Run(async money => { await money.UpdateAsync(edit); return true; });
            await Confirm(receiveId);
            await Check(200, 800, 1000);
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(receiveId));
            await Check(200, 800, 1000);

            var pay = new CreateMoneyDto
            {
                Action = MoneyAction.Pay, Reason = MoneyReason.SupplierPayment,
                FromAccountId = bankId, SupplierId = supplier.Id, PurchaseInvoiceId = purchase.Id,
                Amount = 150
            };
            var payId = await Run(money => money.CreateAsync(pay));
            await Confirm(payId);
            await Check(50, 800, 850);
            await using (var context = new ApplicationDbContext(options, null!))
            {
                Assert.Equal(200, (await context.SalesInvoices.SingleAsync()).PaidAmount);
                Assert.Equal(150, (await context.PurchaseInvoices.SingleAsync()).PaidAmount);
                Assert.Equal(800, (await context.SalesInvoices.SingleAsync()).BalanceAmount);
                Assert.Equal(850, (await context.PurchaseInvoices.SingleAsync()).BalanceAmount);
                Assert.Equal(CustomerPaymentStatus.Posted, (await context.CustomerPayments.SingleAsync()).Status);
                Assert.Equal(SupplierPaymentStatus.Posted, (await context.SupplierPayments.SingleAsync()).Status);
            }

            pay.Amount = 100;
            var insufficientId = await Run(money => money.CreateAsync(pay));
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(insufficientId));
            await Check(50, 800, 850);

            // The supplier ledger rejects this after confirmation is staged.
            // The surrounding transaction must roll back the bank and voucher too.
            pay.SupplierId = noDebtSupplier.Id;
            pay.PurchaseInvoiceId = null;
            pay.Amount = 10;
            var rejectedId = await Run(money => money.CreateAsync(pay));
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(rejectedId));
            await Check(50, 800, 850);
            await using (var context = new ApplicationDbContext(options, null!))
            {
                Assert.False(await context.SupplierPayments.AnyAsync(payment => payment.Id == rejectedId));
                Assert.False(await context.SupplierTransactions.AnyAsync(entry => entry.ReferenceId == rejectedId));
                Assert.Equal(TransactionStatus.Draft, (await context.Transactions.FindAsync(rejectedId))!.Status);
            }

            receive.Amount = 801;
            await Assert.ThrowsAsync<InvalidOperationException>(() => Run(money => money.CreateAsync(receive)));
            receive.Amount = 10.001m;
            await Assert.ThrowsAsync<InvalidOperationException>(() => Run(money => money.CreateAsync(receive)));
            receive.Amount = 10;
            receive.CustomerId = Guid.NewGuid();
            await Assert.ThrowsAsync<InvalidOperationException>(() => Run(money => money.CreateAsync(receive)));
            receive.CustomerId = customer.Id;

            // A general receipt updates the customer's currency balance without
            // allocating it to a particular invoice.
            receive.SalesInvoiceId = null;
            receive.Amount = 100;
            var generalId = await Run(money => money.CreateAsync(receive));
            await Confirm(generalId);
            await Check(150, 700, 850);

            async Task<Guid> Reverse(Guid id, string reason = "Entered by mistake")
            {
                return await Run(money => money.ReversePaymentAsync(new ReversePaymentDto
                {
                    TransactionId = id,
                    Reason = reason
                }));
            }

            await Assert.ThrowsAsync<InvalidOperationException>(() => Reverse(receiveId));
            await Assert.ThrowsAsync<InvalidOperationException>(() => Reverse(insufficientId));
            await Assert.ThrowsAsync<InvalidOperationException>(() => Reverse(payId, " "));
            await Check(150, 700, 850);
            await using (var context = new ApplicationDbContext(options, null!))
            {
                Assert.False(await context.Transactions.AnyAsync(entry => entry.ReversesTransactionId != null));
                Assert.Equal(200, (await context.SalesInvoices.SingleAsync()).PaidAmount);
            }

            // Revalidate active parties at confirmation, not just draft creation.
            var inactiveId = await Run(money => money.CreateAsync(receive));
            customer.IsActive = false;
            await setup.SaveChangesAsync();
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(inactiveId));
            customer.IsActive = true;
            await setup.SaveChangesAsync();

            receive.SalesInvoiceId = sale.Id;
            receive.Amount = 50;
            var duplicateId = await Run(money => money.CreateAsync(receive));
            async Task<bool> TryConfirm()
            {
                try { await Confirm(duplicateId); return true; }
                catch (InvalidOperationException) { return false; }
            }
            var results = await Task.WhenAll(TryConfirm(), TryConfirm());
            Assert.Single(results, success => success);
            await Check(200, 650, 850);
            await using (var context = new ApplicationDbContext(options, null!))
            {
                Assert.Equal(1, await context.CustomerPayments.CountAsync(payment => payment.Id == duplicateId));
                Assert.Equal(1, await context.CustomerTransactions.CountAsync(entry => entry.ReferenceId == duplicateId));
                Assert.Equal(250, (await context.SalesInvoices.SingleAsync()).PaidAmount);
            }

            // Simultaneous attempts must restore the supplier debt and bank funds only once.
            async Task<Guid?> TryReverseSupplier()
            {
                try { return await Reverse(payId); }
                catch (InvalidOperationException) { return null; }
            }
            var supplierReversals = await Task.WhenAll(TryReverseSupplier(), TryReverseSupplier());
            var supplierReversalId = Assert.Single(supplierReversals, id => id.HasValue)!.Value;
            await Check(350, 650, 1000);

            var customerReversalId = await Reverse(receiveId, " Wrong customer ");
            await Check(150, 850, 1000);
            await Assert.ThrowsAsync<InvalidOperationException>(() => Reverse(receiveId));
            await Assert.ThrowsAsync<InvalidOperationException>(() => Reverse(customerReversalId));
            var onAccountReversalId = await Reverse(generalId);
            await Check(50, 950, 1000);

            var read = await Run(money => money.GetByIdAsync(customerReversalId));
            Assert.Equal(receiveId, read!.ReversesTransactionId);
            Assert.Equal("Wrong customer", read.ReversalReason);
            Assert.Equal(TransactionStatus.Confirmed, read.Status);
            await using (var context = new ApplicationDbContext(options, null!))
            {
                var salesInvoice = await context.SalesInvoices.SingleAsync();
                Assert.Equal(50, salesInvoice.PaidAmount);
                Assert.Equal(950, salesInvoice.BalanceAmount);
                var purchaseInvoice = await context.PurchaseInvoices.SingleAsync();
                Assert.Equal(0, purchaseInvoice.PaidAmount);
                Assert.Equal(1000, purchaseInvoice.BalanceAmount);
                Assert.Equal(3, await context.Transactions.CountAsync(entry => entry.ReversesTransactionId != null));
                Assert.Equal(200, (await context.CustomerTransactions.SingleAsync(entry => entry.ReferenceId == customerReversalId)).Debit);
                Assert.Equal(100, (await context.CustomerTransactions.SingleAsync(entry => entry.ReferenceId == onAccountReversalId)).Debit);
                Assert.Equal(150, (await context.SupplierTransactions.SingleAsync(entry => entry.ReferenceId == supplierReversalId)).Credit);
                Assert.Equal(CustomerPaymentStatus.Posted, (await context.CustomerPayments.FindAsync(receiveId))!.Status);
                Assert.Equal(SupplierPaymentStatus.Posted, (await context.SupplierPayments.FindAsync(payId))!.Status);
            }
        }
        finally
        {
            await setup.Database.EnsureDeletedAsync();
        }
    }
}
