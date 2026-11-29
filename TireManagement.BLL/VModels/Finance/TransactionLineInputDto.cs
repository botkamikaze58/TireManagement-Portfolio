using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Finance;

public class TransactionLineInputDto
{
    public Guid AccountId { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}
