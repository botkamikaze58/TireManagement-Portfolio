using System.ComponentModel.DataAnnotations;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.VModels.Finance;

public class CreateMoneyDto
{
    public Guid? CustomerId { get; set; }
    public Guid? SupplierId { get; set; }
    public Guid? SalesInvoiceId { get; set; }
    public Guid? PurchaseInvoiceId { get; set; }
    public MoneyAction Action { get; set; }
    public Guid? FromAccountId { get; set; }
    public Guid? ToAccountId { get; set; }
    public MoneyReason? Reason { get; set; }

    [Range(typeof(decimal), "0.0001", "999999999999999.9999")]
    public decimal Amount { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}
