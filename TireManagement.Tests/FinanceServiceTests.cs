using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using TireManagement.BLL.Common;
using TireManagement.BLL.Mapper;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class FinanceServiceTests
{
    [Fact]
    public void FinanceProfilesHaveCompleteMappings()
    {
        var configuration = new MapperConfiguration(config =>
        {
            config.AddProfile<AccountProfile>();
            config.AddProfile<TransactionProfile>();
            config.AddProfile<MoneyTransferProfile>();
            config.AddProfile<MoneyProfile>();
        }, NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();
    }

    [Fact]
    public async Task FinanceServicesLinkAccountsValidateDraftsAndPreserveHistory()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new ApplicationDbContext(options, null!);
        var unit = new UnitOfWork(context);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();
        var accountService = new AccountService(unit, mapper);
        var transactionService = new TransactionService(unit, mapper, new MoneyPaymentService(unit, new CustomerAccountService(unit), new SupplierAccountService(unit)));
        var financialService = new CashBankAccountService(unit, mapper);

        await Assert.ThrowsAsync<InvalidOperationException>(() => accountService.GetAllAsync());
        var currency = new Currency { Code = "AED", NameEn = "Dirham" };
        var otherCurrency = new Currency { Code = "USD", NameEn = "Dollar" };
        var company = new Company { NameEn = "Our company", BaseCurrencyId = currency.Id };
        context.AddRange(currency, otherCurrency, company);
        await context.SaveChangesAsync();

        var bankId = await financialService.CreateAsync(new CreateCashBankAccountDto
        {
            Code = "BANK",
            Name = "Our bank",
            BankName = "Bank",
            AccountType = CashBankAccountType.BankAccount,
            CurrencyId = currency.Id
        });
        var bankAccount = await context.Accounts.SingleAsync();
        Assert.Equal(bankId, bankAccount.CashBankAccountId);
        Assert.Equal(company.Id, bankAccount.CompanyId);

        // Simulate a cash or bank account created before the account module existed.
        var oldBank = unit.CashBankAccounts.CreateAccount(new CashBankAccountDetails
        {
            Code = "OLD",
            Name = "Existing bank",
            BankName = "Bank",
            AccountType = CashBankAccountType.BankAccount,
            CurrencyId = currency.Id
        }, company.Id);
        await unit.CashBankAccounts.AddAsync(oldBank);
        await unit.SaveAsync();
        await accountService.LinkExistingCashBankAccountsAsync();
        await accountService.LinkExistingCashBankAccountsAsync();
        Assert.Equal(2, await context.Accounts.CountAsync());

        var capitalId = await accountService.CreateAsync(new CreateAccountDto
        {
            Code = "CAPITAL",
            Name = "Capital",
            AccountType = AccountType.Equity
        });
        await Assert.ThrowsAsync<InvalidOperationException>(() => accountService.CreateAsync(new CreateAccountDto
        {
            Code = " capital ",
            Name = "Duplicate",
            AccountType = AccountType.Equity
        }));
        var capitalDto = (await accountService.GetByIdAsync(capitalId))!;
        var capitalEdit = mapper.Map<UpdateAccountDto>(capitalDto);
        capitalEdit.Name = "Owner capital";
        await accountService.UpdateAsync(capitalEdit);

        var linkedDto = (await accountService.GetByIdAsync(bankAccount.Id))!;
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            accountService.UpdateAsync(mapper.Map<UpdateAccountDto>(linkedDto)));

        var draft = new CreateTransactionDto
        {
            Number = "JE-001",
            CurrencyId = currency.Id,
            Description = "Opening funds",
            Lines = new List<TransactionLineInputDto>
            {
                new() { AccountId = bankAccount.Id, Debit = 100 },
                new() { AccountId = capitalId, Credit = 90 }
            }
        };

        draft.CurrencyId = otherCurrency.Id;
        await Assert.ThrowsAsync<InvalidOperationException>(() => transactionService.CreateAsync(draft));
        draft.CurrencyId = currency.Id;
        draft.Lines[0].Debit = 100.001m;
        await Assert.ThrowsAsync<InvalidOperationException>(() => transactionService.CreateAsync(draft));
        draft.Lines[0].Debit = 100;
        var validAccountId = draft.Lines[1].AccountId;
        draft.Lines[1].AccountId = Guid.NewGuid();
        await Assert.ThrowsAsync<InvalidOperationException>(() => transactionService.CreateAsync(draft));
        draft.Lines[1].AccountId = validAccountId;

        capitalEdit.IsActive = false;
        await accountService.UpdateAsync(capitalEdit);
        await Assert.ThrowsAsync<InvalidOperationException>(() => transactionService.CreateAsync(draft));
        capitalEdit.IsActive = true;
        await accountService.UpdateAsync(capitalEdit);

        // An unbalanced draft is allowed; it has not been confirmed.
        var transactionId = await transactionService.CreateAsync(draft);
        var transactionDto = (await transactionService.GetByIdAsync(transactionId))!;
        Assert.Equal(TransactionStatus.Draft, transactionDto.Status);
        Assert.Equal(100, transactionDto.TotalDebit);
        Assert.Equal(90, transactionDto.TotalCredit);
        Assert.Equal("AED", transactionDto.CurrencyCode);
        Assert.Contains(transactionDto.Lines, line => line.AccountName == "Owner capital");
        Assert.Single(await transactionService.GetAllAsync());
        Assert.Equal(3, (await accountService.GetAllAsync()).Count);

        var transactionEdit = mapper.Map<UpdateTransactionDto>(transactionDto);
        transactionEdit.Lines.Single(line => line.Credit > 0).Credit = 100;
        await transactionService.UpdateAsync(transactionEdit);
        Assert.Equal(100, (await transactionService.GetByIdAsync(transactionId))!.TotalCredit);
        Assert.Equal(2, await context.TransactionLines.CountAsync());

        var bankEdit = mapper.Map<UpdateCashBankAccountDto>((await financialService.GetByIdAsync(bankId))!);
        bankEdit.CurrencyId = otherCurrency.Id;
        await Assert.ThrowsAsync<InvalidOperationException>(() => financialService.UpdateAsync(bankEdit));
        bankEdit.CurrencyId = currency.Id;
        bankEdit.Name = "Renamed bank";
        await financialService.UpdateAsync(bankEdit);
        Assert.Equal("Renamed bank", bankAccount.Name);
        await Assert.ThrowsAsync<InvalidOperationException>(() => financialService.DeleteAsync(bankId));

        await transactionService.CancelAsync(transactionId);
        Assert.Equal(TransactionStatus.Cancelled, (await transactionService.GetByIdAsync(transactionId))!.Status);
        await Assert.ThrowsAsync<InvalidOperationException>(() => transactionService.UpdateAsync(transactionEdit));
        await Assert.ThrowsAsync<InvalidOperationException>(() => transactionService.DeleteAsync(transactionId));

        draft.Number = "JE-002";
        var deletedId = await transactionService.CreateAsync(draft);
        await transactionService.DeleteAsync(deletedId);
        Assert.Null(await transactionService.GetByIdAsync(deletedId));
        await Assert.ThrowsAsync<InvalidOperationException>(() => transactionService.CreateAsync(draft));

        bankEdit.IsActive = false;
        await financialService.UpdateAsync(bankEdit);
        Assert.False(bankAccount.IsActive);

        await financialService.DeleteAsync(oldBank.Id);
        var oldAccount = await context.Accounts.SingleAsync(account => account.CashBankAccountId == oldBank.Id);
        Assert.False(oldAccount.IsActive);
    }
}
