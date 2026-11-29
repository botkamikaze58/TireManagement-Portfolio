using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class TransactionService : ITransactionService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;
    private readonly IMoneyPaymentService _payments;

    public TransactionService(IUnitOfWork unit, IMapper mapper, IMoneyPaymentService payments)
    {
        _unit = unit;
        _mapper = mapper;
        _payments = payments;
    }

    public async Task<List<TransactionDto>> GetAllAsync()
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var transactionQuery = _unit.Transactions.GetQueryable()
            .Where(entry => entry.CompanyId == companyId)
            .OrderByDescending(entry => entry.EntryDate)
            .ThenBy(entry => entry.Number);

        var transactions = await transactionQuery
            .ProjectTo<TransactionDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return transactions;
    }

    public async Task<TransactionDto?> GetByIdAsync(Guid id)
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var transactionQuery = _unit.Transactions.GetQueryable()
            .Where(entry => entry.Id == id && entry.CompanyId == companyId);

        var transaction = await transactionQuery
            .ProjectTo<TransactionDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        return transaction;
    }

    public async Task<Guid> CreateAsync(CreateTransactionDto model)
    {
        ValidateModel(model);
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var normalizedNumber = model.Number.Trim().ToUpper();
        var numberExists = await _unit.Transactions.GetQueryable()
            .IgnoreQueryFilters()
            .AnyAsync(entry => entry.CompanyId == companyId && entry.Number.ToUpper() == normalizedNumber);

        if (numberExists)
        {
            throw new InvalidOperationException("This transaction number is already used, including by a deleted draft.");
        }

        var details = _mapper.Map<TransactionDetails>(model);
        await ValidateDetailsAsync(details, companyId);

        var transaction = _unit.Transactions.CreateTransaction(details, companyId, model.Number);
        await _unit.Transactions.AddAsync(transaction);
        await _unit.SaveAsync();
        return transaction.Id;
    }

    public async Task UpdateAsync(UpdateTransactionDto model)
    {
        ValidateModel(model);
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var transaction = await FindTransactionAsync(model.Id, companyId);
        var details = _mapper.Map<TransactionDetails>(model);
        await ValidateDetailsAsync(details, companyId);

        _unit.Transactions.UpdateDraft(transaction, details);
        await _unit.SaveAsync();
    }

    public async Task CancelAsync(Guid id)
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var transaction = await FindTransactionAsync(id, companyId);
        _unit.Transactions.CancelDraft(transaction);
        await _unit.SaveAsync();
    }

    public async Task ConfirmAsync(Guid id)
    {
        // Keep the balance check and confirmation together so simultaneous
        // withdrawals cannot both spend the same available money.
        await _unit.BeginSerializableTransactionAsync();
        try
        {
            var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
            var transaction = await FindTransactionAsync(id, companyId);
            if (transaction.Status != TransactionStatus.Draft)
            {
                throw new InvalidOperationException("Only a draft transaction can be confirmed.");
            }

            if (transaction.EntryDate.Date > DateTime.Today)
            {
                throw new InvalidOperationException("A future-dated transaction cannot be confirmed yet.");
            }

            var details = _mapper.Map<TransactionDetails>(transaction);
            await ValidateDetailsAsync(details, companyId);
            await EnsureEnoughMoneyAsync(transaction, companyId);

            _unit.Transactions.ConfirmTransaction(transaction);
            await _payments.RecordAsync(transaction);
            await _unit.CommitTransactionAsync();
        }
        catch (DbUpdateConcurrencyException error)
        {
            await _unit.RollbackTransactionAsync();
            throw new InvalidOperationException("This transaction changed while you were confirming it. Reload the page and review it again.", error);
        }
        catch (Exception error) when (IsDatabaseConflict(error))
        {
            await _unit.RollbackTransactionAsync();
            throw new InvalidOperationException("Another transaction is updating these accounts. Reload the page and try again.", error);
        }
        catch
        {
            await _unit.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<Guid> ReversePaymentAsync(ReversePaymentDto model)
    {
        ArgumentNullException.ThrowIfNull(model);
        await _unit.BeginSerializableTransactionAsync();
        try
        {
            var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
            var original = await FindTransactionAsync(model.TransactionId, companyId);
            var alreadyReversed = await _unit.Transactions.GetQueryable()
                .IgnoreQueryFilters()
                .AnyAsync(entry => entry.ReversesTransactionId == original.Id);

            if (alreadyReversed)
            {
                throw new InvalidOperationException("This payment has already been reversed.");
            }

            var number = "REV-" + Guid.NewGuid().ToString("N");
            var reversal = _unit.Transactions.CreatePaymentReversal(original, model.Reason, number);
            await EnsureEnoughMoneyAsync(reversal, companyId);
            await _payments.RecordReversalAsync(original, reversal);
            await _unit.Transactions.AddAsync(reversal);
            await _unit.CommitTransactionAsync();
            return reversal.Id;
        }
        catch (Exception error) when (error is DbUpdateConcurrencyException || IsDatabaseConflict(error))
        {
            await _unit.RollbackTransactionAsync();
            throw new InvalidOperationException("The payment or its balances changed. Reload the page and try again.", error);
        }
        catch
        {
            await _unit.RollbackTransactionAsync();
            throw;
        }
    }

    private async Task EnsureEnoughMoneyAsync(Transaction transaction, Guid companyId)
    {
        var accountIds = transaction.Lines.Select(line => line.AccountId).Distinct().ToList();
        var cashAccounts = await _unit.Accounts.GetQueryable()
            .Where(account => accountIds.Contains(account.Id) && account.CashBankAccountId != null)
            .Select(account => new { account.Id, account.Name, account.CashBankAccountId })
            .ToListAsync();

        var balances = await _unit.Transactions.GetCashBankBalancesAsync(companyId);
        foreach (var account in cashAccounts)
        {
            var amountChange = transaction.Lines
                .Where(line => line.AccountId == account.Id)
                .Sum(line => line.Debit - line.Credit);
            var currentBalance = balances.GetValueOrDefault(account.CashBankAccountId!.Value);
            if (currentBalance + amountChange < 0)
            {
                throw new InvalidOperationException($"Not enough money in {account.Name}. Available balance: {currentBalance:N2}.");
            }
        }
    }

    private static bool IsDatabaseConflict(Exception error)
    {
        for (Exception? cause = error; cause != null; cause = cause.InnerException)
        {
            if (cause is Microsoft.Data.SqlClient.SqlException sqlError &&
                (sqlError.Number == 1205 || sqlError.Number == 1222))
            {
                return true;
            }
        }

        return false;
    }

    public async Task DeleteAsync(Guid id)
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var transaction = await FindTransactionAsync(id, companyId);
        _unit.Transactions.DeleteDraft(transaction);
        await _unit.SaveAsync();
    }

    private async Task<Transaction> FindTransactionAsync(Guid id, Guid companyId)
    {
        var transaction = await _unit.Transactions.GetWithLinesAsync(id);
        if (transaction == null || transaction.IsDeleted || transaction.CompanyId != companyId)
        {
            throw new InvalidOperationException("Transaction not found.");
        }

        return transaction;
    }

    private async Task ValidateDetailsAsync(TransactionDetails details, Guid companyId)
    {
        await _payments.ValidateAsync(details, companyId);
        var currency = await _unit.Currencies.GetByIdAsync(details.CurrencyId);
        if (currency == null || !currency.IsActive)
        {
            throw new InvalidOperationException("Select an active currency for this transaction.");
        }

        var accountIds = details.Lines
            .Select(line => line.AccountId)
            .Distinct()
            .ToList();

        var accounts = await _unit.Accounts.GetQueryable()
            .Where(account => accountIds.Contains(account.Id) &&
                account.CompanyId == companyId && account.IsActive)
            .ToListAsync();

        if (accounts.Count != accountIds.Count)
        {
            throw new InvalidOperationException("Every line must use an active account belonging to your company.");
        }

        // The database stores four decimal places. Never silently round input.
        var allowedDecimalPlaces = Math.Min(currency.DecimalPlaces, 4);
        foreach (var line in details.Lines)
        {
            if (decimal.Round(line.Debit, allowedDecimalPlaces) != line.Debit || decimal.Round(line.Credit, allowedDecimalPlaces) != line.Credit)
            {
                throw new InvalidOperationException($"Transaction amounts in {currency.Code} can have at most {allowedDecimalPlaces} decimal places.");
            }

            if (line.Debit > 999999999999999.9999m || line.Credit > 999999999999999.9999m)
            {
                throw new InvalidOperationException("The transaction amount is too large.");
            }
        }

        foreach (var account in accounts)
        {
            if (!account.CashBankAccountId.HasValue)
            {
                continue;
            }

            var financialAccount = await _unit.CashBankAccounts.GetByIdAsync(account.CashBankAccountId.Value);
            if (financialAccount == null || financialAccount.IsDeleted ||
                !financialAccount.IsActive || financialAccount.CompanyId != companyId)
            {
                throw new InvalidOperationException("The linked treasury or bank account is unavailable.");
            }

            if (financialAccount.CurrencyId != details.CurrencyId)
            {
                throw new InvalidOperationException($"The currency of {financialAccount.Name} must match the transaction currency.");
            }
        }
    }

    private static void ValidateModel(object model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var errors = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), errors, true);
        if (!isValid)
        {
            throw new InvalidOperationException(errors[0].ErrorMessage);
        }

        var lines = model is CreateTransactionDto create? create.Lines : ((UpdateTransactionDto)model).Lines;

        foreach (var line in lines)
        {
            if (line == null)
            {
                throw new InvalidOperationException("A transaction line cannot be empty.");
            }
        }
    }
}
