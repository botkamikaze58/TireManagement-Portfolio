using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class CashBankAccountService : ICashBankAccountService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public CashBankAccountService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<List<CashBankAccountDto>> GetAllAsync()
    {
        var companyId = await GetCompanyIdAsync();
        var accounts = _unit.CashBankAccounts.GetQueryable()
            .Where(account => account.CompanyId == companyId && !account.IsDeleted)
            .OrderBy(account => account.Name);

        var results = await accounts
            .ProjectTo<CashBankAccountDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        var balances = await _unit.Transactions.GetCashBankBalancesAsync(companyId);
        foreach (var account in results)
        {
            account.Balance = balances.GetValueOrDefault(account.Id);
        }
        return results;
    }

    public async Task<CashBankAccountDto?> GetByIdAsync(Guid id)
    {
        var companyId = await GetCompanyIdAsync();
        var accounts = _unit.CashBankAccounts.GetQueryable()
            .Where(account => account.Id == id && account.CompanyId == companyId && !account.IsDeleted);

        var result = await accounts
            .ProjectTo<CashBankAccountDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        if (result != null)
        {
            var balances = await _unit.Transactions.GetCashBankBalancesAsync(companyId);
            result.Balance = balances.GetValueOrDefault(result.Id);
        }
        return result;
    }

    public async Task<Guid> CreateAsync(CreateCashBankAccountDto model)
    {
        var companyId = await GetCompanyIdAsync();
        await ValidateAccountAsync(model, companyId);

        var details = _mapper.Map<CashBankAccountDetails>(model);
        var account = _unit.CashBankAccounts.CreateAccount(details, companyId);
        await _unit.CashBankAccounts.AddAsync(account);
        await CashBankAccountLink.EnsureAsync(_unit, account);
        await _unit.SaveAsync();
        return account.Id;
    }

    public async Task UpdateAsync(UpdateCashBankAccountDto model)
    {
        var companyId = await GetCompanyIdAsync();
        var account = await FindAccountAsync(model.Id, companyId);
        await ValidateAccountAsync(model, companyId, account.Id);

        var linkedAccount = await CashBankAccountLink.EnsureAsync(_unit, account);
        var hasHistory = await CashBankAccountLink.HasTransactionHistoryAsync(_unit, linkedAccount.Id);
        var identityChanged = account.CurrencyId != model.CurrencyId ||
            account.AccountType != model.AccountType ||
            account.WarehouseId != model.WarehouseId;

        if (hasHistory && identityChanged)
        {
            throw new InvalidOperationException("This account is used in a transaction. Its currency, type and warehouse cannot be changed.");
        }

        var details = _mapper.Map<CashBankAccountDetails>(model);
        _unit.CashBankAccounts.UpdateAccount(account, details);
        CashBankAccountLink.Update(_unit, _mapper, linkedAccount, account);
        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var companyId = await GetCompanyIdAsync();
        var account = await FindAccountAsync(id, companyId);
        var linkedAccount = await CashBankAccountLink.EnsureAsync(_unit, account);
        var hasHistory = await CashBankAccountLink.HasTransactionHistoryAsync(_unit, linkedAccount.Id);
        if (hasHistory)
        {
            throw new InvalidOperationException("This account is used in a transaction. Deactivate it instead of deleting it.");
        }

        _unit.CashBankAccounts.DeleteAccount(account);
        CashBankAccountLink.Update(_unit, _mapper, linkedAccount, account);
        await _unit.SaveAsync();
    }

    private async Task<Guid> GetCompanyIdAsync()
    {
        return await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
    }

    private async Task<CashBankAccount> FindAccountAsync(Guid id, Guid companyId)
    {
        var account = await _unit.CashBankAccounts.GetByIdAsync(id);
        if (account == null || account.IsDeleted || account.CompanyId != companyId)
            throw new InvalidOperationException("Cash or bank account not found.");
        return account;
    }

    private async Task ValidateAccountAsync(CreateCashBankAccountDto model, Guid companyId, Guid? currentAccountId = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(model, new ValidationContext(model), errors, true))
            throw new InvalidOperationException(errors[0].ErrorMessage);

        var currencyExists = await _unit.Currencies.ExistsAsync(currency =>
            currency.Id == model.CurrencyId && currency.IsActive);
        if (!currencyExists)
            throw new InvalidOperationException("Select an active currency for this account.");

        if (model.AccountType == CashBankAccountType.WarehouseTreasury)
        {
            var warehouseExists = await _unit.Warehouses.ExistsAsync(warehouse =>
                warehouse.Id == model.WarehouseId && warehouse.IsActive && !warehouse.IsDeleted);
            if (!warehouseExists)
                throw new InvalidOperationException("Select an active warehouse for this treasury.");
        }

        var otherAccounts = _unit.CashBankAccounts.GetQueryable()
            .Where(account => account.CompanyId == companyId && !account.IsDeleted);
        if (currentAccountId.HasValue)
        {
            var accountBeingEditedId = currentAccountId.Value;
            otherAccounts = otherAccounts.Where(account => account.Id != accountBeingEditedId);
        }

        var normalizedCode = model.Code.Trim().ToUpper();
        var codeExists = await otherAccounts.AnyAsync(account => account.Code.ToUpper() == normalizedCode);
        if (codeExists)
            throw new InvalidOperationException("Another cash or bank account already uses this code.");

        if (model.AccountType == CashBankAccountType.WarehouseTreasury)
        {
            var treasuryExists = await otherAccounts.AnyAsync(account =>
                account.AccountType == CashBankAccountType.WarehouseTreasury &&
                account.WarehouseId == model.WarehouseId && account.CurrencyId == model.CurrencyId);
            if (treasuryExists)
                throw new InvalidOperationException("This warehouse already has a treasury in this currency. Use or reactivate the existing account.");
        }
    }
}
