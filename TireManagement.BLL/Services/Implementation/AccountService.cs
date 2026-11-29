using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class AccountService : IAccountService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public AccountService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<List<AccountDto>> GetAllAsync()
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var accountQuery = _unit.Accounts.GetQueryable()
            .Where(account => account.CompanyId == companyId)
            .OrderBy(account => account.Code);

        var accounts = await accountQuery
            .ProjectTo<AccountDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return accounts;
    }

    public async Task<AccountDto?> GetByIdAsync(Guid id)
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var accountQuery = _unit.Accounts.GetQueryable()
            .Where(account => account.Id == id && account.CompanyId == companyId);

        var account = await accountQuery
            .ProjectTo<AccountDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        return account;
    }

    public async Task<Guid> CreateAsync(CreateAccountDto model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        await EnsureCodeIsUniqueAsync(model.Code, companyId);

        var details = _mapper.Map<AccountDetails>(model);
        var account = _unit.Accounts.CreateAccount(details, companyId);

        await _unit.Accounts.AddAsync(account);
        await _unit.SaveAsync();
        return account.Id;
    }

    public async Task UpdateAsync(UpdateAccountDto model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var account = await _unit.Accounts.GetByIdAsync(model.Id);

        if (account == null || account.IsDeleted || account.CompanyId != companyId)
        {
            throw new InvalidOperationException("Account not found.");
        }

        if (account.CashBankAccountId.HasValue)
        {
            throw new InvalidOperationException("Edit this linked account through Cash & Banks.");
        }

        await EnsureCodeIsUniqueAsync(model.Code, companyId, account.Id);
        var details = _mapper.Map<AccountDetails>(model);
        _unit.Accounts.UpdateAccount(account, details);
        await _unit.SaveAsync();
    }

    // Run once when setting up finance for accounts created before account support.
    // Calling it again is safe: existing links are reused.
    public async Task LinkExistingCashBankAccountsAsync()
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        var accounts = await _unit.CashBankAccounts.GetQueryable()
            .Where(account => account.CompanyId == companyId)
            .ToListAsync();

        foreach (var account in accounts)
        {
            var linkedAccount = await CashBankAccountLink.EnsureAsync(_unit, account);
            CashBankAccountLink.Update(_unit, _mapper, linkedAccount, account);
        }

        await _unit.SaveAsync();
    }

    private async Task EnsureCodeIsUniqueAsync(string code, Guid companyId, Guid? currentAccountId = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidOperationException("Enter a account code.");
        }

        var accountQuery = _unit.Accounts.GetQueryable()
            .IgnoreQueryFilters()
            .Where(account => account.CompanyId == companyId);

        if (currentAccountId.HasValue)
        {
            var editedAccountId = currentAccountId.Value;
            accountQuery = accountQuery.Where(account => account.Id != editedAccountId);
        }

        var normalizedCode = code.Trim().ToUpper();
        var codeExists = await accountQuery.AnyAsync(account => account.Code.ToUpper() == normalizedCode);

        if (codeExists)
        {
            throw new InvalidOperationException("Another account already uses this code.");
        }
    }
}
