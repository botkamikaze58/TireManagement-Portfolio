using TireManagement.DAL.Entities.Finance;

namespace TireManagement.DAL.Repos.Abstraction;

public interface IAccountRepo : IGenericRepository<Account>
{
    Account CreateAccount(AccountDetails details, Guid companyId);
    void UpdateAccount(Account account, AccountDetails details);
}
