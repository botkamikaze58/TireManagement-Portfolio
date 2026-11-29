using TireManagement.DAL.Entities.Finance;

namespace TireManagement.Tests;

public class TransactionTests
{
    private static TransactionDetails Details() => new()
    {
        CurrencyId = Guid.NewGuid(),
        Description = "Transfer to bank",
        Lines = new()
        {
            new() { AccountId = Guid.NewGuid(), Debit = 2000 },
            new() { AccountId = Guid.NewGuid(), Credit = 2000 }
        }
    };

    [Fact]
    public void BalancedTransactionPostsOnceAndCannotBeEditedOrDeleted()
    {
        var details = Details();
        var transaction = new Transaction();
        transaction.Create(details, Guid.NewGuid(), "JE-001");
        details.Lines[0].Debit = 9999;
        Assert.Equal(2000, transaction.TotalDebit);
        transaction.Confirm();
        Assert.Equal(TransactionStatus.Confirmed, transaction.Status);
        Assert.NotNull(transaction.ConfirmedAt);
        Assert.Throws<InvalidOperationException>(() => transaction.Confirm());
        Assert.Throws<InvalidOperationException>(() => transaction.Update(details));
        Assert.Throws<InvalidOperationException>(() => transaction.Cancel());
        Assert.Throws<InvalidOperationException>(() => transaction.Delete());
        Assert.Throws<InvalidOperationException>(() => transaction.Create(details, Guid.NewGuid(), "OTHER"));
    }

    [Fact]
    public void UnbalancedDraftCanBeCorrectedButCannotBePosted()
    {
        var details = Details();
        details.Lines[1].Credit = 1500;
        var transaction = new Transaction();
        transaction.Create(details, Guid.NewGuid(), "JE-002");
        Assert.Throws<InvalidOperationException>(() => transaction.Confirm());
        Assert.Equal(TransactionStatus.Draft, transaction.Status);
        details.Lines[1].Credit = 2000;
        transaction.Update(details);
        transaction.Confirm();
        Assert.Equal(transaction.TotalDebit, transaction.TotalCredit);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-1, 0)]
    [InlineData(10, 10)]
    public void InvalidLinesDoNotReplaceExistingDraft(decimal debit, decimal credit)
    {
        var details = Details();
        var transaction = new Transaction();
        transaction.Create(details, Guid.NewGuid(), "JE-003");
        details.Lines[0].Debit = debit;
        details.Lines[0].Credit = credit;
        Assert.Throws<InvalidOperationException>(() => transaction.Update(details));
        Assert.Equal(2000, transaction.TotalDebit);
    }

    [Fact]
    public void CancelledAndDeletedDraftsCannotPost()
    {
        var cancelled = new Transaction();
        cancelled.Create(Details(), Guid.NewGuid(), "JE-004");
        cancelled.Cancel();
        Assert.Equal(TransactionStatus.Cancelled, cancelled.Status);
        Assert.NotNull(cancelled.CancelledAt);
        Assert.Throws<InvalidOperationException>(() => cancelled.Confirm());
        var deleted = new Transaction();
        deleted.Create(Details(), Guid.NewGuid(), "JE-005");
        deleted.Delete();
        Assert.Throws<InvalidOperationException>(() => deleted.Confirm());
    }

    [Fact]
    public void BankAccountMustBeAnAssetAndItsLinkCannotBeChanged()
    {
        var details = new AccountDetails
        {
            Code = "BANK", Name = "Company bank", AccountType = AccountType.Expense,
            CashBankAccountId = Guid.NewGuid()
        };
        var account = new Account();
        Assert.Throws<InvalidOperationException>(() => account.Create(details, Guid.NewGuid()));
        details.AccountType = AccountType.Asset;
        account.Create(details, Guid.NewGuid());
        details.CashBankAccountId = Guid.NewGuid();
        Assert.Throws<InvalidOperationException>(() => account.Update(details));
    }
}
