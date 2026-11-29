using TireManagement.DAL.Entities.Finance;
using TireManagement.BLL.VModels.Finance;

namespace TireManagement.BLL.Services.Abstraction;

public interface IMoneyPaymentService
{
    Task ValidateAsync(TransactionDetails details, Guid companyId);
    Task RecordAsync(Transaction transaction);
    Task RecordReversalAsync(Transaction original, Transaction reversal);
    Task<List<MoneyInvoiceDto>> GetInvoicesAsync(Guid? customerId, Guid? supplierId, Guid currencyId);
}
