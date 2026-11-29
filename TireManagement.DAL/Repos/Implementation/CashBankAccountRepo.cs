using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation;

public class CashBankAccountRepo : GenericRepository<CashBankAccount>, ICashBankAccountRepo
{
    public CashBankAccountRepo(ApplicationDbContext context): base(context)
    {
    }

    public CashBankAccount CreateAccount(CashBankAccountDetails details, Guid companyId)
    {
        var account = new CashBankAccount();
        account.Create(details, companyId);
        return account;
    }

    public void UpdateAccount(CashBankAccount account, CashBankAccountDetails details)
    {
        account.Update(details);
    }

    public void DeleteAccount(CashBankAccount account)
    {
        account.Delete();
    }
}
