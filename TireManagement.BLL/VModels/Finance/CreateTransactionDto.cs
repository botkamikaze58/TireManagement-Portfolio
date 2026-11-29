using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Finance;

public class CreateTransactionDto
{
    public Guid? CustomerId { get; set; }
    public Guid? SupplierId { get; set; }
    public Guid? SalesInvoiceId { get; set; }
    public Guid? PurchaseInvoiceId { get; set; }
    [Required, MaxLength(50)]
    public string Number { get; set; } = string.Empty;

    public DateTime EntryDate { get; set; } = DateTime.Today;
    public Guid CurrencyId { get; set; }

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ReferenceNumber { get; set; }

    [Required, MinLength(1)]
    public List<TransactionLineInputDto> Lines { get; set; } = new();
}
