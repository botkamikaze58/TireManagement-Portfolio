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

public class MoneyServiceTests
{
    [Fact]
    public async Task AddPayAndTransferShareOneHistoryAndPreserveExistingRecords()
    {
        var databaseName = "TireMoneyTest_" + Guid.NewGuid().ToString("N");
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer($"Server=(localdb)\\MSSQLLocalDB;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        await using var setup = new ApplicationDbContext(options, null!);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();

        async Task<TResult> Run<TResult>(Func<MoneyService, Task<TResult>> operation)
        {
            await using var context = new ApplicationDbContext(options, null!);
            var unit = new UnitOfWork(context);
            var transactions = new TransactionService(unit, mapper, new MoneyPaymentService(unit, new CustomerAccountService(unit), new SupplierAccountService(unit)));
            return await operation(new MoneyService(unit, transactions, mapper));
        }

        async Task Confirm(Guid id)
        {
            await Run(async money => { await money.ConfirmAsync(id); return true; });
        }

        async Task<decimal> Balance(Guid id)
        {
            await using var context = new ApplicationDbContext(options, null!);
            var bankService = new CashBankAccountService(new UnitOfWork(context), mapper);
            return (await bankService.GetByIdAsync(id))!.Balance;
        }

        try
        {
            await setup.Database.EnsureCreatedAsync();
            var currency = new Currency { Code = "AED", NameEn = "Dirham" };
            var usd = new Currency { Code = "USD", NameEn = "Dollar" };
            var company = new Company { NameEn = "Our company", BaseCurrencyId = currency.Id };
            setup.AddRange(currency, usd, company);
            await setup.SaveChangesAsync();
            var unit = new UnitOfWork(setup);
            // Existing bank without a linked account must work without visiting Accounts.
            var bank = unit.CashBankAccounts.CreateAccount(new CashBankAccountDetails
            {
                Code = "BANK", Name = "Bank", BankName = "Bank",
                AccountType = CashBankAccountType.BankAccount, CurrencyId = currency.Id
            }, company.Id);
            await unit.CashBankAccounts.AddAsync(bank);
            await unit.SaveAsync();
            var banks = new CashBankAccountService(unit, mapper);
            var secondId = await banks.CreateAsync(new CreateCashBankAccountDto
            {
                Code = "SECOND", Name = "Second", BankName = "Second",
                AccountType = CashBankAccountType.BankAccount, CurrencyId = currency.Id
            });
            var usdId = await banks.CreateAsync(new CreateCashBankAccountDto
            {
                Code = "USD", Name = "USD", BankName = "USD",
                AccountType = CashBankAccountType.BankAccount, CurrencyId = usd.Id
            });

            var add = new CreateMoneyDto
            {
                Action = MoneyAction.Add, ToAccountId = bank.Id,
                Reason = MoneyReason.OwnerContribution, Amount = 1000, Notes = "Opening money"
            };
            var addId = await Run(money => money.CreateAsync(add));
            Assert.Equal(0, await Balance(bank.Id));
            var addDto = (await Run(money => money.GetByIdAsync(addId)))!;
            Assert.Equal(MoneyAction.Add, addDto.Action);
            var edit = mapper.Map<UpdateMoneyDto>(addDto);
            edit.Amount = 1200;
            await Run(async money => { await money.UpdateAsync(edit); return true; });
            await Confirm(addId);
            Assert.Equal(1200, await Balance(bank.Id));
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(addId));
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                Run(async money => { await money.UpdateAsync(edit); return true; }));
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                Run(async money => { await money.DeleteAsync(addId); return true; }));

            var pay = new CreateMoneyDto
            {
                Action = MoneyAction.Pay, FromAccountId = bank.Id,
                Reason = MoneyReason.Expense, Amount = 200, Notes = "Rent"
            };
            var payId = await Run(money => money.CreateAsync(pay));
            await Confirm(payId);
            Assert.Equal(1000, await Balance(bank.Id));

            var transfer = new CreateMoneyDto
            {
                Action = MoneyAction.Transfer, FromAccountId = bank.Id,
                ToAccountId = secondId, Amount = 300
            };
            var transferId = await Run(money => money.CreateAsync(transfer));
            await Confirm(transferId);
            Assert.Equal(700, await Balance(bank.Id));
            Assert.Equal(300, await Balance(secondId));
            var history = await Run(money => money.GetAllAsync());
            Assert.Equal(3, history.Count);
            Assert.Contains(history, item => item.Action == MoneyAction.Add);
            Assert.Contains(history, item => item.Action == MoneyAction.Pay);
            Assert.Contains(history, item => item.Action == MoneyAction.Transfer);

            transfer.ToAccountId = bank.Id;
            await Assert.ThrowsAsync<InvalidOperationException>(() => Run(money => money.CreateAsync(transfer)));
            transfer.ToAccountId = usdId;
            await Assert.ThrowsAsync<InvalidOperationException>(() => Run(money => money.CreateAsync(transfer)));
            pay.Reason = MoneyReason.OtherIncome;
            await Assert.ThrowsAsync<InvalidOperationException>(() => Run(money => money.CreateAsync(pay)));
            pay.Reason = MoneyReason.Expense;
            pay.Amount = 701;
            var tooMuch = await Run(money => money.CreateAsync(pay));
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(tooMuch));
            Assert.Equal(700, await Balance(bank.Id));
            await Run(async money => { await money.DeleteAsync(tooMuch); return true; });

            add.Reason = MoneyReason.OtherIncome;
            add.Amount = 10;
            var incomeId = await Run(money => money.CreateAsync(add));
            await Confirm(incomeId);
            pay.Reason = MoneyReason.OwnerWithdrawal;
            pay.Amount = 20;
            var ownerPay = await Run(money => money.CreateAsync(pay));
            await Confirm(ownerPay);
            Assert.Equal(690, await Balance(bank.Id));

            // Unbalanced old manual drafts stay visible, with no unsafe confirm/edit.
            await using var legacyContext = new ApplicationDbContext(options, null!);
            var legacyUnit = new UnitOfWork(legacyContext);
            var linkedBank = await legacyContext.Accounts.SingleAsync(account => account.CashBankAccountId == bank.Id);
            var owner = await legacyContext.Accounts.SingleAsync(account => account.Code == "MONEY-EQUITY");
            var transactions = new TransactionService(legacyUnit, mapper, new MoneyPaymentService(legacyUnit, new CustomerAccountService(legacyUnit), new SupplierAccountService(legacyUnit)));
            var legacyId = await transactions.CreateAsync(new CreateTransactionDto
            {
                Number = "OLD", CurrencyId = currency.Id, Description = "Old unfinished record",
                Lines = new List<TransactionLineInputDto>
                {
                    new() { AccountId = linkedBank.Id, Debit = 50 },
                    new() { AccountId = owner.Id, Credit = 20 }
                }
            });
            var legacy = (await Run(money => money.GetByIdAsync(legacyId)))!;
            Assert.Equal(MoneyAction.PreviousRecord, legacy.Action);
            Assert.False(legacy.CanEdit);
            await Assert.ThrowsAsync<InvalidOperationException>(() => Confirm(legacyId));
            Assert.Equal(6, (await Run(money => money.GetAllAsync())).Count);
        }
        finally
        {
            await setup.Database.EnsureDeletedAsync();
        }
    }
}
