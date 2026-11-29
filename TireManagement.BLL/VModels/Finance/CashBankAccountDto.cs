using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.VModels.Finance;

public class CashBankAccountDto
{
    public decimal Balance { get; set; }
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public CashBankAccountType AccountType { get; set; }
    public Guid CurrencyId { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public Guid? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public bool IsActive { get; set; }
}
