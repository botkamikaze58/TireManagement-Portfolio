using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

// Changes are saved together with the financial account by the calling service.
internal static class CashBankAccountLink
{
    public static async Task<Account> EnsureAsync(IUnitOfWork unit, CashBankAccount account)
    {
        var linkedAccount = await unit.Accounts.GetQueryable()
            .SingleOrDefaultAsync(linkedAccount => linkedAccount.CashBankAccountId == account.Id);

        if (linkedAccount != null)
        {
            return linkedAccount;
        }

        var details = new AccountDetails
        {
            Code = "F-" + account.Id.ToString("N")[..28],
            Name = account.Name,
            AccountType = AccountType.Asset,
            CashBankAccountId = account.Id,
            IsActive = account.IsActive
        };

        linkedAccount = unit.Accounts.CreateAccount(details, account.CompanyId);
        await unit.Accounts.AddAsync(linkedAccount);
        return linkedAccount;
    }

    public static void Update(IUnitOfWork unit, IMapper mapper, Account linkedAccount, CashBankAccount account)
    {
        var details = mapper.Map<AccountDetails>(linkedAccount);
        details.Name = account.Name;
        details.IsActive = account.IsActive && !account.IsDeleted;
        unit.Accounts.UpdateAccount(linkedAccount, details);
    }

    public static async Task<bool> HasTransactionHistoryAsync(IUnitOfWork unit, Guid linkedAccountId)
    {
        // Include deleted drafts so a previously used account keeps its identity.
        var hasHistory = await unit.Transactions.GetQueryable()
            .IgnoreQueryFilters()
            .AnyAsync(entry => entry.Lines.Any(line => line.AccountId == linkedAccountId));

        return hasHistory;
    }
}
