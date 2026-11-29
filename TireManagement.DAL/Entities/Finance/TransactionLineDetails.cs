namespace TireManagement.DAL.Entities.Finance;

public class TransactionLineDetails
{
    public Guid AccountId { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }
}
