namespace TireManagement.BLL.VModels.Finance;

public class TransactionLineDto
{
    public Guid? CashBankAccountId { get; set; }
    public string? CashBankAccountName { get; set; }
    public TireManagement.DAL.Entities.Finance.AccountType AccountType { get; set; }
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }
}
