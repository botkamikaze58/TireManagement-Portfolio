namespace TireManagement.DAL.Entities.Finance;

public class CashBankAccountDetails
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public CashBankAccountType AccountType { get; set; }
    public Guid CurrencyId { get; set; }
    public Guid? WarehouseId { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public bool IsActive { get; set; } = true;
}
