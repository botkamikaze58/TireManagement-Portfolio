using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.VModels.Finance;

public class AccountDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AccountType AccountType { get; set; }
    public bool IsActive { get; set; }
    public Guid? CashBankAccountId { get; set; }
}
