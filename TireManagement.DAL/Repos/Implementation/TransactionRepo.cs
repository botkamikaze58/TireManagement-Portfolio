using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation;

public class TransactionRepo : GenericRepository<Transaction>, ITransactionRepo
{
    private readonly ApplicationDbContext _context;

    public TransactionRepo(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public Transaction CreateTransaction(TransactionDetails details, Guid companyId, string number)
    {
        var entry = new Transaction();
        entry.Create(details, companyId, number);
        return entry;
    }

    public async Task<Transaction?> GetWithLinesAsync(Guid id)
    {
        var entry = await _dbSet
            .Include(transaction => transaction.Lines)
            .FirstOrDefaultAsync(transaction => transaction.Id == id && !transaction.IsDeleted);

        return entry;
    }

    public Transaction CreatePaymentReversal(Transaction original, string reason, string number)
    {
        EnsureLinesAreLoaded(original);
        var reversal = new Transaction();
        reversal.CreatePaymentReversal(original, reason, number);
        return reversal;
    }

    public void UpdateDraft(Transaction entry, TransactionDetails details)
    {
        EnsureLinesAreLoaded(entry);
        entry.Update(details);

        // New lines already have GUIDs, so mark them as inserts explicitly.
        foreach (var line in entry.Lines)
        {
            _context.Entry(line).State = EntityState.Added;
        }

        // Check the transaction's row version even when only its lines changed.
        _context.Entry(entry).Property(transaction => transaction.Description).IsModified = true;
    }

    public async Task<Dictionary<Guid, decimal>> GetCashBankBalancesAsync(Guid companyId)
    {
        var balances = await _dbSet
            .Where(transaction => transaction.CompanyId == companyId &&
                transaction.Status == TransactionStatus.Confirmed)
            .SelectMany(transaction => transaction.Lines)
            .Where(line => line.Account.CompanyId == companyId &&
                line.Account.CashBankAccountId != null &&
                line.Account.CashBankAccount!.CurrencyId == line.Transaction.CurrencyId)
            .GroupBy(line => line.Account.CashBankAccountId!.Value)
            .Select(group => new
            {
                AccountId = group.Key,
                Balance = group.Sum(line => line.Debit - line.Credit)
            })
            .ToDictionaryAsync(balance => balance.AccountId, balance => balance.Balance);

        return balances;
    }

    public void ConfirmTransaction(Transaction entry)
    {
        EnsureLinesAreLoaded(entry);
        entry.Confirm();
    }

    public void CancelDraft(Transaction entry)
    {
        entry.Cancel();
    }

    public void DeleteDraft(Transaction entry)
    {
        entry.Delete();
    }

    private void EnsureLinesAreLoaded(Transaction entry)
    {
        var trackedEntry = _context.Entry(entry);
        if (trackedEntry.State == EntityState.Detached ||
            !trackedEntry.Collection(transaction => transaction.Lines).IsLoaded)
        {
            throw new InvalidOperationException("Load the transaction using GetWithLinesAsync before updating or confirming it.");
        }
    }
}
