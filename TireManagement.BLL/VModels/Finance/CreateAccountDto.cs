using System.ComponentModel.DataAnnotations;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.VModels.Finance;

public class CreateAccountDto
{
    [Required, MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [EnumDataType(typeof(AccountType))]
    public AccountType AccountType { get; set; }

    public bool IsActive { get; set; } = true;
}
