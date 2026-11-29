using TireManagement.DAL.Entities.Finance;

namespace TireManagement.BLL.VModels.Finance;

public class MoneyTransferDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime EntryDate { get; set; }
    public Guid FromAccountId { get; set; }
    public string FromAccountName { get; set; } = string.Empty;
    public Guid ToAccountId { get; set; }
    public string ToAccountName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public TransactionStatus Status { get; set; }
}
