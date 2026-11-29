using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Finance;

public class ReversePaymentDto
{
    public Guid TransactionId { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}
