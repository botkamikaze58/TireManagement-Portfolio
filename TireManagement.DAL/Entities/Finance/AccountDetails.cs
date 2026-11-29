namespace TireManagement.DAL.Entities.Finance;

public class AccountDetails
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AccountType AccountType { get; set; }
    public Guid? CashBankAccountId { get; set; }
    public bool IsActive { get; set; } = true;
}
