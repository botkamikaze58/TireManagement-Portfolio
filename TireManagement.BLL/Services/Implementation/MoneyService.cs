using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class MoneyService : IMoneyService
{
    private readonly IUnitOfWork _unit;
    private readonly ITransactionService _transactions;
    private readonly IMapper _mapper;

    public MoneyService(IUnitOfWork unit, ITransactionService transactions, IMapper mapper)
    {
        _unit = unit;
        _transactions = transactions;
        _mapper = mapper;
    }

    public async Task<List<MoneyDto>> GetAllAsync()
    {
        var transactions = await _transactions.GetAllAsync();
        var reversalIds = transactions
            .Where(transaction => transaction.ReversesTransactionId.HasValue)
            .ToDictionary(transaction => transaction.ReversesTransactionId!.Value, transaction => transaction.Id);
        var records = new List<MoneyDto>();
        foreach (var transaction in transactions)
        {
            var record = ToMoneyRecord(transaction);
            if (reversalIds.TryGetValue(record.Id, out var reversalId))
            {
                record.ReversalTransactionId = reversalId;
            }
            records.Add(record);
        }

        return records;
    }

    public async Task<MoneyDto?> GetByIdAsync(Guid id)
    {
        var transaction = await _transactions.GetByIdAsync(id);
        if (transaction == null)
        {
            return null;
        }

        var record = ToMoneyRecord(transaction);
        if (record.CanReversePayment)
        {
            record.ReversalTransactionId = await _unit.Transactions.GetQueryable()
                .Where(entry => entry.ReversesTransactionId == id)
                .Select(entry => (Guid?)entry.Id)
                .SingleOrDefaultAsync();
        }

        return record;
    }

    public async Task<Guid> CreateAsync(CreateMoneyDto model)
    {
        await _unit.BeginTransactionAsync();
        try
        {
            var transaction = await BuildTransactionAsync(model);
            transaction.Number = "M-" + Guid.NewGuid().ToString("N");
            var id = await _transactions.CreateAsync(transaction);
            await _unit.CommitTransactionAsync();
            return id;
        }
        catch
        {
            await _unit.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task UpdateAsync(UpdateMoneyDto model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var existing = await RequireRecordAsync(model.Id);
        if (!existing.CanEdit || existing.Action != model.Action)
        {
            throw new InvalidOperationException("Only a draft can be edited, and its action cannot be changed.");
        }

        await _unit.BeginTransactionAsync();
        try
        {
            var original = (await _transactions.GetByIdAsync(model.Id))!;
            var transaction = await BuildTransactionAsync(model, original);
            var update = _mapper.Map<UpdateTransactionDto>(transaction);
            update.Id = model.Id;
            update.EntryDate = original.EntryDate;
            update.ReferenceNumber = original.ReferenceNumber;
            await _transactions.UpdateAsync(update);
            await _unit.CommitTransactionAsync();
        }
        catch
        {
            await _unit.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task ConfirmAsync(Guid id)
    {
        var record = await RequireRecordAsync(id);
        if (!record.CanEdit)
        {
            throw new InvalidOperationException("Only an Add, Pay or Transfer draft can be confirmed here.");
        }

        await _transactions.ConfirmAsync(id);
    }

    public async Task DeleteAsync(Guid id)
    {
        await RequireRecordAsync(id);
        await _transactions.DeleteAsync(id);
    }

    public Task<Guid> ReversePaymentAsync(ReversePaymentDto model)
    {
        return _transactions.ReversePaymentAsync(model);
    }

    private async Task<MoneyDto> RequireRecordAsync(Guid id)
    {
        var record = await GetByIdAsync(id);
        if (record == null)
        {
            throw new InvalidOperationException("Money record not found.");
        }

        return record;
    }

    private MoneyDto ToMoneyRecord(TransactionDto transaction)
    {
        var record = _mapper.Map<MoneyDto>(transaction);
        if (transaction.ReversesTransactionId.HasValue)
        {
            var bankLine = transaction.Lines.SingleOrDefault(line => line.CashBankAccountId.HasValue);
            record.FromAccountName = transaction.CustomerId.HasValue ? bankLine?.CashBankAccountName : transaction.SupplierName;
            record.ToAccountName = transaction.CustomerId.HasValue ? transaction.CustomerName : bankLine?.CashBankAccountName;
            return record;
        }
        if (transaction.Lines.Count != 2 || transaction.TotalDebit <= 0 ||
            transaction.TotalDebit != transaction.TotalCredit)
        {
            return record;
        }

        var incoming = transaction.Lines.SingleOrDefault(line => line.Debit > 0);
        var outgoing = transaction.Lines.SingleOrDefault(line => line.Credit > 0);
        if (incoming == null || outgoing == null || incoming.AccountId == outgoing.AccountId)
        {
            return record;
        }

        if (transaction.CustomerId.HasValue && incoming.CashBankAccountId.HasValue)
        {
            record.Action = MoneyAction.Add;
            record.Reason = MoneyReason.CustomerPayment;
        }
        else if (transaction.SupplierId.HasValue && outgoing.CashBankAccountId.HasValue)
        {
            record.Action = MoneyAction.Pay;
            record.Reason = MoneyReason.SupplierPayment;
        }
        else if (incoming.CashBankAccountId.HasValue && outgoing.CashBankAccountId.HasValue)
        {
            record.Action = MoneyAction.Transfer;
        }
        else if (incoming.CashBankAccountId.HasValue &&
            (outgoing.AccountType == AccountType.Equity || outgoing.AccountType == AccountType.Income))
        {
            record.Action = MoneyAction.Add;
            record.Reason = outgoing.AccountType == AccountType.Equity
                ? MoneyReason.OwnerContribution : MoneyReason.OtherIncome;
        }
        else if (outgoing.CashBankAccountId.HasValue &&
            (incoming.AccountType == AccountType.Equity || incoming.AccountType == AccountType.Expense))
        {
            record.Action = MoneyAction.Pay;
            record.Reason = incoming.AccountType == AccountType.Equity
                ? MoneyReason.OwnerWithdrawal : MoneyReason.Expense;
        }
        else
        {
            return record;
        }

        record.FromAccountId = outgoing.CashBankAccountId;
        record.FromAccountName = outgoing.CashBankAccountName;
        record.ToAccountId = incoming.CashBankAccountId;
        record.ToAccountName = incoming.CashBankAccountName;
        return record;
    }

    private async Task<CreateTransactionDto> BuildTransactionAsync(CreateMoneyDto model, TransactionDto? original = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (model.Action != MoneyAction.Add && model.Action != MoneyAction.Pay && model.Action != MoneyAction.Transfer)
        {
            throw new InvalidOperationException("Choose Add, Pay or Transfer.");
        }

        if (model.Amount <= 0 || model.Amount > 999999999999999.9999m)
        {
            throw new InvalidOperationException("Enter a valid amount greater than zero.");
        }

        if (model.Notes?.Length > 500)
        {
            throw new InvalidOperationException("Notes cannot exceed 500 characters.");
        }

        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        CashBankAccount? fromAccount = null;
        CashBankAccount? toAccount = null;
        if (model.Action != MoneyAction.Add)
        {
            fromAccount = await FindAccountAsync(model.FromAccountId, companyId);
        }

        if (model.Action != MoneyAction.Pay)
        {
            toAccount = await FindAccountAsync(model.ToAccountId, companyId);
        }

        if (model.Action == MoneyAction.Transfer &&
            (fromAccount!.Id == toAccount!.Id || fromAccount.CurrencyId != toAccount.CurrencyId))
        {
            throw new InvalidOperationException("Choose two different accounts using the same currency.");
        }

        var currencyId = (fromAccount ?? toAccount)!.CurrencyId;
        var currency = await _unit.Currencies.GetByIdAsync(currencyId);
        if (currency == null || !currency.IsActive)
        {
            throw new InvalidOperationException("This account's currency is inactive.");
        }

        var decimalPlaces = Math.Min(currency.DecimalPlaces, 4);
        if (decimal.Round(model.Amount, decimalPlaces) != model.Amount)
        {
            throw new InvalidOperationException($"Amounts in {currency.Code} can have at most {decimalPlaces} decimal places.");
        }

        Account? otherAccount = null;
        if (model.Action != MoneyAction.Transfer)
        {
            var validReason = model.Action == MoneyAction.Add
                ? model.Reason == MoneyReason.OwnerContribution || model.Reason == MoneyReason.OtherIncome || model.Reason == MoneyReason.CustomerPayment
                : model.Reason == MoneyReason.Expense || model.Reason == MoneyReason.OwnerWithdrawal || model.Reason == MoneyReason.SupplierPayment;
            if (!validReason)
            {
                throw new InvalidOperationException("Select a valid source or reason for this action.");
            }
            if (model.Reason == MoneyReason.CustomerPayment && (!model.CustomerId.HasValue || model.CustomerId == Guid.Empty))
            {
                throw new InvalidOperationException("Select the customer who paid.");
            }
            if (model.Reason == MoneyReason.SupplierPayment && (!model.SupplierId.HasValue || model.SupplierId == Guid.Empty))
            {
                throw new InvalidOperationException("Select the supplier you are paying.");
            }

            // Keep the original category when editing older records.
            if (original != null && ToMoneyRecord(original).Reason == model.Reason)
            {
                var originalLine = original.Lines.Single(line => !line.CashBankAccountId.HasValue);
                otherAccount = await _unit.Accounts.GetByIdAsync(originalLine.AccountId);
            }
            else
            {
                otherAccount = await GetReasonAccountAsync(model.Reason!.Value, companyId);
            }

            if (otherAccount == null || !otherAccount.IsActive || otherAccount.IsDeleted)
            {
                throw new InvalidOperationException("The source or reason for this existing record is inactive. Delete the draft and create a new one.");
            }
        }

        var fromLink = fromAccount == null ? otherAccount! : await CashBankAccountLink.EnsureAsync(_unit, fromAccount);
        var toLink = toAccount == null ? otherAccount! : await CashBankAccountLink.EnsureAsync(_unit, toAccount);

        // Save automatic account setup inside the surrounding database transaction.
        await _unit.SaveAsync();

        return new CreateTransactionDto
        {
            CustomerId = model.Action == MoneyAction.Add && model.Reason == MoneyReason.CustomerPayment ? model.CustomerId : null,
            SalesInvoiceId = model.Action == MoneyAction.Add && model.Reason == MoneyReason.CustomerPayment ? model.SalesInvoiceId : null,
            SupplierId = model.Action == MoneyAction.Pay && model.Reason == MoneyReason.SupplierPayment ? model.SupplierId : null,
            PurchaseInvoiceId = model.Action == MoneyAction.Pay && model.Reason == MoneyReason.SupplierPayment ? model.PurchaseInvoiceId : null,
            EntryDate = DateTime.Today,
            CurrencyId = currencyId,
            Description = string.IsNullOrWhiteSpace(model.Notes) ? model.Action + " money" : model.Notes.Trim(),
            Lines = new List<TransactionLineInputDto>
            {
                new() { AccountId = fromLink.Id, Credit = model.Amount },
                new() { AccountId = toLink.Id, Debit = model.Amount }
            }
        };
    }

    private async Task<CashBankAccount> FindAccountAsync(Guid? id, Guid companyId)
    {
        if (!id.HasValue || id.Value == Guid.Empty)
        {
            throw new InvalidOperationException("Select a cash or bank account.");
        }

        var account = await _unit.CashBankAccounts.GetByIdAsync(id.Value);
        if (account == null || account.IsDeleted || !account.IsActive || account.CompanyId != companyId)
        {
            throw new InvalidOperationException("Select an active cash or bank account belonging to your company.");
        }

        return account;
    }

    private async Task<Account> GetReasonAccountAsync(MoneyReason reason, Guid companyId)
    {
        var type = reason == MoneyReason.OtherIncome ? AccountType.Income
            : reason == MoneyReason.Expense ? AccountType.Expense
            : reason == MoneyReason.CustomerPayment ? AccountType.Asset
            : reason == MoneyReason.SupplierPayment ? AccountType.Liability : AccountType.Equity;
        var code = reason == MoneyReason.CustomerPayment ? "MONEY-CUSTOMERS"
            : reason == MoneyReason.SupplierPayment ? "MONEY-SUPPLIERS"
            : "MONEY-" + type.ToString().ToUpperInvariant();
        var account = await _unit.Accounts.GetQueryable()
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(item => item.CompanyId == companyId && item.Code == code);

        if (account != null)
        {
            if (account.AccountType != type || account.CashBankAccountId.HasValue ||
                account.IsDeleted || !account.IsActive)
            {
                throw new InvalidOperationException("The automatic money account is unavailable. Its setup needs to be corrected.");
            }

            return account;
        }

        var details = new AccountDetails
        {
            Code = code,
            Name = reason == MoneyReason.CustomerPayment ? "Customer payments"
                : reason == MoneyReason.SupplierPayment ? "Supplier payments"
                : type == AccountType.Equity ? "Owner money"
                : type == AccountType.Income ? "Other income" : "Expenses",
            AccountType = type,
            IsActive = true
        };
        account = _unit.Accounts.CreateAccount(details, companyId);
        await _unit.Accounts.AddAsync(account);
        return account;
    }
}
