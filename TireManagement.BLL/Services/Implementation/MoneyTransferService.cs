using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

// A transfer uses the existing transaction and its two lines.
// This keeps one confirmation process and one source of account balances.
public class MoneyTransferService : IMoneyTransferService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;
    private readonly ITransactionService _transactions;

    public MoneyTransferService(IUnitOfWork unit, IMapper mapper, ITransactionService transactions)
    {
        _unit = unit;
        _mapper = mapper;
        _transactions = transactions;
    }

    public async Task<List<MoneyTransferDto>> GetAllAsync()
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var transfers = await TransferQuery(companyId)
            .OrderByDescending(transaction => transaction.CreatedDate)
            .ProjectTo<MoneyTransferDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return transfers;
    }

    public async Task<MoneyTransferDto?> GetByIdAsync(Guid id)
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var transfer = await TransferQuery(companyId)
            .Where(transaction => transaction.Id == id)
            .ProjectTo<MoneyTransferDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        return transfer;
    }

    public async Task<Guid> CreateAsync(CreateMoneyTransferDto model)
    {
        var transaction = await BuildTransactionAsync(model);
        transaction.Number = "TR-" + Guid.NewGuid().ToString("N");
        var id = await _transactions.CreateAsync(transaction);
        return id;
    }

    public async Task UpdateAsync(UpdateMoneyTransferDto model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var existing = await RequireTransferAsync(model.Id);
        var transaction = await BuildTransactionAsync(model);
        var update = _mapper.Map<UpdateTransactionDto>(transaction);
        update.Id = model.Id;
        update.EntryDate = existing.EntryDate;
        await _transactions.UpdateAsync(update);
    }

    public async Task ConfirmAsync(Guid id)
    {
        await RequireTransferAsync(id);
        await _transactions.ConfirmAsync(id);
    }

    public async Task DeleteAsync(Guid id)
    {
        await RequireTransferAsync(id);
        await _transactions.DeleteAsync(id);
    }

    private async Task<MoneyTransferDto> RequireTransferAsync(Guid id)
    {
        var transfer = await GetByIdAsync(id);
        if (transfer == null)
        {
            throw new InvalidOperationException("Money transfer not found.");
        }

        return transfer;
    }

    private IQueryable<Transaction> TransferQuery(Guid companyId)
    {
        return _unit.Transactions.GetQueryable()
            .Where(transaction => transaction.CompanyId == companyId &&
                transaction.Lines.Count == 2 &&
                transaction.Lines.All(line => line.Account.CashBankAccountId != null) &&
                transaction.Lines.Select(line => line.AccountId).Distinct().Count() == 2 &&
                transaction.Lines.Count(line => line.Debit > 0) == 1 &&
                transaction.Lines.Count(line => line.Credit > 0) == 1 &&
                transaction.Lines.Sum(line => line.Debit) == transaction.Lines.Sum(line => line.Credit));
    }

    private async Task<CreateTransactionDto> BuildTransactionAsync(CreateMoneyTransferDto model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        if (model.FromAccountId == Guid.Empty || model.ToAccountId == Guid.Empty)
        {
            throw new InvalidOperationException("Select both the From and To accounts.");
        }

        if (model.FromAccountId == model.ToAccountId)
        {
            throw new InvalidOperationException("Choose two different accounts.");
        }

        if (model.Amount <= 0)
        {
            throw new InvalidOperationException("Enter an amount greater than zero.");
        }

        var fromAccount = await FindCashBankAccountAsync(model.FromAccountId, companyId);
        var toAccount = await FindCashBankAccountAsync(model.ToAccountId, companyId);
        if (fromAccount.CurrencyId != toAccount.CurrencyId)
        {
            throw new InvalidOperationException("Both accounts must use the same currency.");
        }

        var linkedAccounts = await _unit.Accounts.GetQueryable()
            .Where(account => account.CompanyId == companyId && account.IsActive &&
                (account.CashBankAccountId == fromAccount.Id || account.CashBankAccountId == toAccount.Id))
            .ToListAsync();

        var fromLink = linkedAccounts.SingleOrDefault(account => account.CashBankAccountId == fromAccount.Id);
        var toLink = linkedAccounts.SingleOrDefault(account => account.CashBankAccountId == toAccount.Id);
        if (fromLink == null || toLink == null)
        {
            throw new InvalidOperationException("These accounts need active linked accounts. Open Accounts and use Link existing financial accounts.");
        }

        return new CreateTransactionDto
        {
            EntryDate = DateTime.Today,
            CurrencyId = fromAccount.CurrencyId,
            Description = "Transfer from " + fromAccount.Name + " to " + toAccount.Name,
            Lines = new List<TransactionLineInputDto>
            {
                new() { AccountId = fromLink.Id, Credit = model.Amount },
                new() { AccountId = toLink.Id, Debit = model.Amount }
            }
        };
    }

    private async Task<CashBankAccount> FindCashBankAccountAsync(Guid id, Guid companyId)
    {
        var account = await _unit.CashBankAccounts.GetByIdAsync(id);
        if (account == null || account.IsDeleted || !account.IsActive || account.CompanyId != companyId)
        {
            throw new InvalidOperationException("Select active cash or bank accounts belonging to your company.");
        }

        return account;
    }
}
