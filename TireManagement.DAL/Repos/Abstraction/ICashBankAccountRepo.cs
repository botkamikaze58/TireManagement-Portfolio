using TireManagement.DAL.Entities.Finance;

namespace TireManagement.DAL.Repos.Abstraction;

public interface ICashBankAccountRepo : IGenericRepository<CashBankAccount>
{
    CashBankAccount CreateAccount(CashBankAccountDetails details, Guid companyId);
    void UpdateAccount(CashBankAccount account, CashBankAccountDetails details);
    void DeleteAccount(CashBankAccount account);
}
