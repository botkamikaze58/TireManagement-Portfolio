using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class TransactionRepositoryTests
{
    [Fact]
    public async Task DraftReplacementPersistsNewLinesAndPostingProtectsTheTransaction()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options, null!);
        var unit = new UnitOfWork(context);
        var companyId = Guid.NewGuid();
        var cashDetails = new AccountDetails
        {
            Code = "CASH",
            Name = "Cash",
            AccountType = AccountType.Asset,
            IsActive = true
        };
        var cash = unit.Accounts.CreateAccount(cashDetails, companyId);
        var capital = unit.Accounts.CreateAccount(new AccountDetails
        {
            Code = "CAPITAL",
            Name = "Capital",
            AccountType = AccountType.Equity,
            IsActive = true
        }, companyId);

        Assert.Equal(EntityState.Detached, context.Entry(cash).State);
        await unit.Accounts.AddAsync(cash);
        await unit.Accounts.AddAsync(capital);

        var details = new TransactionDetails
        {
            EntryDate = DateTime.Today,
            CurrencyId = Guid.NewGuid(),
            Description = "Opening funds",
            Lines = new List<TransactionLineDetails>
            {
                new() { AccountId = cash.Id, Debit = 100 },
                new() { AccountId = capital.Id, Credit = 100 }
            }
        };
        var transaction = unit.Transactions.CreateTransaction(details, companyId, "JE-001");
        Assert.Equal(EntityState.Detached, context.Entry(transaction).State);
        await unit.Transactions.AddAsync(transaction);
        Assert.Empty(await context.Transactions.AsNoTracking().ToListAsync());
        await unit.SaveAsync();
        var originalLineIds = transaction.Lines.Select(line => line.Id).ToList();

        context.ChangeTracker.Clear();
        transaction = (await unit.Transactions.GetWithLinesAsync(transaction.Id))!;
        Assert.Equal(2, transaction.Lines.Count);
        details.Lines[0].Debit = 250;
        details.Lines[1].Credit = 250;
        unit.Transactions.UpdateDraft(transaction, details);
        Assert.Equal(EntityState.Modified, context.Entry(transaction).State);
        await unit.SaveAsync();

        context.ChangeTracker.Clear();
        transaction = (await unit.Transactions.GetWithLinesAsync(transaction.Id))!;
        Assert.Equal(250, transaction.TotalDebit);
        Assert.Equal(2, await context.TransactionLines.CountAsync());
        Assert.DoesNotContain(transaction.Lines, line => originalLineIds.Contains(line.Id));

        unit.Transactions.ConfirmTransaction(transaction);
        await unit.SaveAsync();
        Assert.Throws<InvalidOperationException>(() => unit.Transactions.UpdateDraft(transaction, details));
        Assert.Throws<InvalidOperationException>(() => unit.Transactions.DeleteDraft(transaction));

        cash = (await unit.Accounts.GetByIdAsync(cash.Id))!;
        cashDetails.Name = "Main cash";
        unit.Accounts.UpdateAccount(cash, cashDetails);
        await unit.SaveAsync();
        Assert.Equal("Main cash", (await context.Accounts.AsNoTracking().SingleAsync(account => account.Id == cash.Id)).Name);

        var deletedDraft = unit.Transactions.CreateTransaction(details, companyId, "JE-002");
        await unit.Transactions.AddAsync(deletedDraft);
        await unit.SaveAsync();
        unit.Transactions.DeleteDraft(deletedDraft);
        await unit.SaveAsync();
        Assert.Null(await unit.Transactions.GetWithLinesAsync(deletedDraft.Id));
        Assert.Equal(2, await context.TransactionLines.CountAsync());
        Assert.Equal(4, await context.TransactionLines.IgnoreQueryFilters().CountAsync());
    }

    [Fact]
    public void SqlServerModelDefinesConcurrencyPrecisionAndUniqueLinks()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModelOnly;Trusted_Connection=True")
            .Options;
        using var context = new ApplicationDbContext(options, null!);
        var transaction = context.Model.FindEntityType(typeof(Transaction))!;
        Assert.True(transaction.FindProperty(nameof(Transaction.RowVersion))!.IsConcurrencyToken);
        Assert.Equal("_lines", transaction.FindNavigation(nameof(Transaction.Lines))!.FieldInfo!.Name);

        var line = context.Model.FindEntityType(typeof(TransactionLine))!;
        Assert.Equal(19, line.FindProperty(nameof(TransactionLine.Debit))!.GetPrecision());
        Assert.Equal(4, line.FindProperty(nameof(TransactionLine.Credit))!.GetScale());

        var account = context.Model.FindEntityType(typeof(Account))!;
        Assert.Contains(account.GetIndexes(), index => index.IsUnique &&
            index.Properties.SingleOrDefault(property => property.Name == nameof(Account.CashBankAccountId)) != null);
    }
}
