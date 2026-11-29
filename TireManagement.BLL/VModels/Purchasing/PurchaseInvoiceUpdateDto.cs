using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Purchasing;

public class PurchaseInvoiceUpdateDto : PurchaseInvoiceFormDto
{
    [Required]
    public Guid Id { get; set; }
}
