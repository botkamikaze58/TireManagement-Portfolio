using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class CashBankAccountTests
{
    [Fact]
    public async Task RepositoryUsesEntityMethodsAndLeavesSavingToUnitOfWork()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ApplicationDbContext(options, null!);
        var unit = new UnitOfWork(context);
        var companyId = Guid.NewGuid();
        var details = new CashBankAccountDetails
        {
            Code = " MAIN-AED ", Name = " Main treasury ",
            AccountType = CashBankAccountType.WarehouseTreasury,
            WarehouseId = Guid.NewGuid(), CurrencyId = Guid.NewGuid()
        };

        var account = unit.CashBankAccounts.CreateAccount(details, companyId);
        Assert.Equal(EntityState.Detached, context.Entry(account).State);
        Assert.Equal(companyId, account.CompanyId);
        Assert.Equal("MAIN-AED", account.Code);

        await unit.CashBankAccounts.AddAsync(account);
        Assert.Empty(await context.CashBankAccounts.AsNoTracking().ToListAsync());
        await unit.SaveAsync();
        Assert.Single(await unit.CashBankAccounts.GetAllAsync());

        details.Name = "Updated treasury";
        unit.CashBankAccounts.UpdateAccount(account, details);
        Assert.Equal("Main treasury", (await context.CashBankAccounts.AsNoTracking().SingleAsync()).Name);
        await unit.SaveAsync();
        Assert.Equal("Updated treasury", (await context.CashBankAccounts.AsNoTracking().SingleAsync()).Name);
        Assert.Equal(companyId, account.CompanyId);

        unit.CashBankAccounts.DeleteAccount(account);
        await unit.SaveAsync();
        Assert.Empty(await unit.CashBankAccounts.GetAllAsync());
        var deletedAccount = await context.CashBankAccounts.IgnoreQueryFilters().SingleAsync();
        Assert.True(deletedAccount.IsDeleted);
        Assert.False(deletedAccount.IsActive);
    }

    [Fact]
    public void TreasuryRequiresWarehouseAndBankAccountMustBeShared()
    {
        var account = new CashBankAccount();
        var companyId = Guid.NewGuid();
        var details = new CashBankAccountDetails
        {
            Code = "CASH", Name = "Cash", CurrencyId = Guid.NewGuid(),
            AccountType = CashBankAccountType.WarehouseTreasury
        };
        Assert.Throws<InvalidOperationException>(() => account.Create(details, companyId));
        details.WarehouseId = Guid.NewGuid();
        account.Create(details, companyId);
        details.AccountType = CashBankAccountType.BankAccount;
        details.BankName = "Bank";
        Assert.Throws<InvalidOperationException>(() => account.Update(details));
        details.WarehouseId = null;
        account.Update(details);
        Assert.Null(account.WarehouseId);
        Assert.Equal("Bank", account.BankName);
    }
}
