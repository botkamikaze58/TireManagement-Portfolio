using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation;

public class AccountRepo : GenericRepository<Account>, IAccountRepo
{
    public AccountRepo(ApplicationDbContext context)
        : base(context)
    {
    }

    public Account CreateAccount(AccountDetails details, Guid companyId)
    {
        var account = new Account();
        account.Create(details, companyId);
        return account;
    }

    public void UpdateAccount(Account account, AccountDetails details)
    {
        account.Update(details);
    }
}
