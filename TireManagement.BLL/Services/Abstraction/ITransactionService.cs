using TireManagement.BLL.VModels.Finance;

namespace TireManagement.BLL.Services.Abstraction;

public interface ITransactionService
{
    Task<List<TransactionDto>> GetAllAsync();
    Task<TransactionDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CreateTransactionDto model);
    Task UpdateAsync(UpdateTransactionDto model);
    Task ConfirmAsync(Guid id);
    Task<Guid> ReversePaymentAsync(ReversePaymentDto model);
    Task CancelAsync(Guid id);
    Task DeleteAsync(Guid id);
}
