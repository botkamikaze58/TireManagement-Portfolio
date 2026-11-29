using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Finance;

public class CreateMoneyTransferDto
{
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }

    [Range(typeof(decimal), "0.0001", "999999999999999.9999")]
    public decimal Amount { get; set; }
}
