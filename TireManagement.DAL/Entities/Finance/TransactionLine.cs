using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Finance;

public class TransactionLine : BaseEntity
{
    private TransactionLine()
    {
    }

    // A transaction owns its lines; changes go through the transaction's draft update method.
    internal TransactionLine(TransactionLineDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        if (details.AccountId == Guid.Empty)
            throw new InvalidOperationException("Select a account for every line.");
        if (details.Debit < 0 || details.Credit < 0 || (details.Debit > 0) == (details.Credit > 0))
            throw new InvalidOperationException("Each line needs either a positive debit or a positive credit, not both.");
        if (details.Description?.Length > 500)
            throw new InvalidOperationException("Line description cannot exceed 500 characters.");

        AccountId = details.AccountId;
        Debit = details.Debit;
        Credit = details.Credit;
        Description = details.Description?.Trim();
    }

    public Guid TransactionId { get; private set; }
    public Transaction Transaction { get; private set; } = null!;
    public Guid AccountId { get; private set; }
    public Account Account { get; private set; } = null!;
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public string? Description { get; private set; }
}
