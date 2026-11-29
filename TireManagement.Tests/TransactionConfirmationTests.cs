using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class TransactionConfirmationTests
{
    [Fact]
    public async Task ConfirmationUpdatesBalancesAndPreventsDoubleSpending()
    {
        // Use a uniquely named disposable SQL database to test real transactions
        // and row versions. This test requires SQL Server LocalDB.
        var databaseName = "TireFinanceConfirmationTest_" + Guid.NewGuid().ToString("N");
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer($"Server=(localdb)\\MSSQLLocalDB;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        await using var setup = new ApplicationDbContext(options, null!);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();
        try
        {
            await setup.Database.EnsureCreatedAsync();
            var currency = new Currency { Code = "AED", NameEn = "Dirham" };
            var company = new Company { NameEn = "Test", BaseCurrencyId = currency.Id };
            setup.AddRange(currency, company);
            await setup.SaveChangesAsync();
            var unit = new UnitOfWork(setup);
            var cashService = new CashBankAccountService(unit, mapper);
            var bankId = await cashService.CreateAsync(new CreateCashBankAccountDto
            {
                Code = "BANK", Name = "Test bank", BankName = "Test bank",
                CurrencyId = currency.Id, AccountType = CashBankAccountType.BankAccount
            });
            var accountId = await setup.Accounts.Select(account => account.Id).SingleAsync();
            var accountService = new AccountService(unit, mapper);
            var capitalId = await accountService.CreateAsync(new CreateAccountDto
            {
                Code = "CAPITAL", Name = "Capital", AccountType = AccountType.Equity
            });

            async Task<Guid> CreateDraft(string number, decimal debit, decimal credit)
            {
                await using var context = new ApplicationDbContext(options, null!);
                var service = new TransactionService(new UnitOfWork(context), mapper, new MoneyPaymentService(new UnitOfWork(context), new CustomerAccountService(new UnitOfWork(context)), new SupplierAccountService(new UnitOfWork(context))));
                return await service.CreateAsync(new CreateTransactionDto
                {
                    Number = number, CurrencyId = currency.Id, Description = "Test",
                    Lines = new List<TransactionLineInputDto>
                    {
                        new() { AccountId = accountId, Debit = debit, Credit = credit },
                        new() { AccountId = capitalId, Debit = credit, Credit = debit }
                    }
                });
            }

            async Task Confirm(Guid id)
            {
                await using var context = new ApplicationDbContext(options, null!);
                var service = new TransactionService(new UnitOfWork(context), mapper, new MoneyPaymentService(new UnitOfWork(context), new CustomerAccountService(new UnitOfWork(context)), new SupplierAccountService(new UnitOfWork(context))));
                await service.ConfirmAsync(id);
            }

            async Task<decimal> Balance()
            {
                await using var context = new ApplicationDbContext(options, null!);
                var service = new CashBankAccountService(new UnitOfWork(context), mapper);
                var account = await service.GetByIdAsync(bankId);
                return account!.Balance;
            }

            var openingId = await CreateDraft("OPEN", 1000, 0);
            Assert.Equal(0, await Balance());
            await Confirm(openingId);
            Assert.Equal(1000, await Balance());
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(openingId));
            Assert.Equal(1000, await Balance());

            await using (var context = new ApplicationDbContext(options, null!))
            {
                var service = new TransactionService(new UnitOfWork(context), mapper, new MoneyPaymentService(new UnitOfWork(context), new CustomerAccountService(new UnitOfWork(context)), new SupplierAccountService(new UnitOfWork(context))));
                var dto = (await service.GetByIdAsync(openingId))!;
                Assert.Equal(TransactionStatus.Confirmed, dto.Status);
                await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(openingId));
                await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelAsync(openingId));
                await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    service.UpdateAsync(mapper.Map<UpdateTransactionDto>(dto)));
            }

            var tooMuchId = await CreateDraft("TOO-MUCH", 0, 1001);
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(tooMuchId));
            Assert.Equal(1000, await Balance());

            var inactiveId = await CreateDraft("INACTIVE", 1, 0);
            currency.IsActive = false;
            await setup.SaveChangesAsync();
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(inactiveId));
            currency.IsActive = true;
            await setup.SaveChangesAsync();

            var unbalancedId = await CreateDraft("UNBALANCED", 20, 0);
            await using (var context = new ApplicationDbContext(options, null!))
            {
                var service = new TransactionService(new UnitOfWork(context), mapper, new MoneyPaymentService(new UnitOfWork(context), new CustomerAccountService(new UnitOfWork(context)), new SupplierAccountService(new UnitOfWork(context))));
                var dto = (await service.GetByIdAsync(unbalancedId))!;
                var edit = mapper.Map<UpdateTransactionDto>(dto);
                edit.Lines.Single(line => line.Credit > 0).Credit = 19;
                await service.UpdateAsync(edit);
            }
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(unbalancedId));
            Assert.Equal(1000, await Balance());

            // Two separate requests attempt to spend 700 of the same 1000.
            var firstId = await CreateDraft("WITHDRAW-1", 0, 700);
            var secondId = await CreateDraft("WITHDRAW-2", 0, 700);
            async Task<bool> TryConfirm(Guid id)
            {
                try { await Confirm(id); return true; }
                catch (InvalidOperationException) { return false; }
            }
            var results = await Task.WhenAll(TryConfirm(firstId), TryConfirm(secondId));
            Assert.Single(results, success => success);
            Assert.Equal(300, await Balance());

            // Two requests confirming the same deposit must only count it once.
            var depositId = await CreateDraft("DEPOSIT", 50, 0);
            var repeated = await Task.WhenAll(TryConfirm(depositId), TryConfirm(depositId));
            Assert.Single(repeated, success => success);
            Assert.Equal(350, await Balance());

            await using (var context = new ApplicationDbContext(options, null!))
            {
                var transferUnit = new UnitOfWork(context);
                var bankService = new CashBankAccountService(transferUnit, mapper);
                var destinationId = await bankService.CreateAsync(new CreateCashBankAccountDto
                {
                    Code = "DEST", Name = "Destination bank", BankName = "Destination",
                    CurrencyId = currency.Id, AccountType = CashBankAccountType.BankAccount
                });
                var transactionService = new TransactionService(transferUnit, mapper, new MoneyPaymentService(transferUnit, new CustomerAccountService(transferUnit), new SupplierAccountService(transferUnit)));
                var transferService = new MoneyTransferService(transferUnit, mapper, transactionService);
                var input = new CreateMoneyTransferDto
                {
                    FromAccountId = bankId, ToAccountId = bankId, Amount = 100
                };
                await Assert.ThrowsAsync<InvalidOperationException>(() => transferService.CreateAsync(input));
                input.ToAccountId = destinationId;
                input.Amount = 0;
                await Assert.ThrowsAsync<InvalidOperationException>(() => transferService.CreateAsync(input));
                input.Amount = 100;
                var transferId = await transferService.CreateAsync(input);
                var transfer = (await transferService.GetByIdAsync(transferId))!;
                Assert.Equal(bankId, transfer.FromAccountId);
                Assert.Equal(destinationId, transfer.ToAccountId);
                Assert.Equal("AED", transfer.CurrencyCode);
                Assert.Equal(100, transfer.Amount);
                Assert.Single(await transferService.GetAllAsync());
                Assert.Null(await transferService.GetByIdAsync(openingId));
                Assert.Equal(350, await Balance());

                var edit = mapper.Map<UpdateMoneyTransferDto>(transfer);
                edit.Amount = 120;
                await transferService.UpdateAsync(edit);
                await transferService.ConfirmAsync(transferId);
                Assert.Equal(230, await Balance());

                var usd = new Currency { Code = "USD", NameEn = "Dollar" };
                context.Currencies.Add(usd);
                await context.SaveChangesAsync();
                var usdBankId = await bankService.CreateAsync(new CreateCashBankAccountDto
                {
                    Code = "USD", Name = "Dollar bank", BankName = "Test",
                    CurrencyId = usd.Id, AccountType = CashBankAccountType.BankAccount
                });
                input.ToAccountId = usdBankId;
                await Assert.ThrowsAsync<InvalidOperationException>(() => transferService.CreateAsync(input));
                input.ToAccountId = destinationId;
                input.Amount = 231;
                var overdrawId = await transferService.CreateAsync(input);
                await Assert.ThrowsAsync<InvalidOperationException>(() => transferService.ConfirmAsync(overdrawId));
                Assert.Equal(230, await Balance());
                input.Amount = 100;
                Assert.Equal(120, (await bankService.GetByIdAsync(destinationId))!.Balance);
                await Assert.ThrowsAsync<InvalidOperationException>(() => transferService.ConfirmAsync(transferId));
                await Assert.ThrowsAsync<InvalidOperationException>(() => transferService.UpdateAsync(edit));
                await Assert.ThrowsAsync<InvalidOperationException>(() => transferService.DeleteAsync(transferId));

                var draftId = await transferService.CreateAsync(input);
                await transferService.DeleteAsync(draftId);
                Assert.Null(await transferService.GetByIdAsync(draftId));
                Assert.Equal(230, await Balance());
            }
        }
        finally
        {
            await setup.Database.EnsureDeletedAsync();
        }
    }
}
