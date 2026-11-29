using System.ComponentModel.DataAnnotations;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.VModels.Finance;

public class CreateCashBankAccountDto
{
    [Required, MaxLength(30)]
    public string Code { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [EnumDataType(typeof(CashBankAccountType))]
    public CashBankAccountType AccountType { get; set; }
    public Guid CurrencyId { get; set; }
    public Guid? WarehouseId { get; set; }
    [MaxLength(200)]
    public string? BankName { get; set; }
    [MaxLength(100)]
    public string? BankAccountNumber { get; set; }
    public bool IsActive { get; set; } = true;
}
