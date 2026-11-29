using TireManagement.DAL.Entities.Finance;

namespace TireManagement.DAL.Repos.Abstraction;

public interface ITransactionRepo : IGenericRepository<Transaction>
{
    Transaction CreateTransaction(TransactionDetails details, Guid companyId, string number);
    Transaction CreatePaymentReversal(Transaction original, string reason, string number);
    Task<Transaction?> GetWithLinesAsync(Guid id);
    Task<Dictionary<Guid, decimal>> GetCashBankBalancesAsync(Guid companyId);
    void UpdateDraft(Transaction entry, TransactionDetails details);
    void ConfirmTransaction(Transaction entry);
    void CancelDraft(Transaction entry);
    void DeleteDraft(Transaction entry);
}
