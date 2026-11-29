using TireManagement.BLL.VModels.Suppliers;

namespace TireManagement.BLL.Services.Abstraction;

public interface ISupplierAccountService
{
    Task AddPurchaseAsync(
        Guid supplierId,
        Guid currencyId,
        decimal exchangeRate,
        decimal amount,
        Guid invoiceId,
        string invoiceNumber);

    Task AddPaymentAsync(
        Guid supplierId,
        Guid currencyId,
        decimal exchangeRate,
        decimal amount,
        Guid paymentId,
        string paymentNumber);

    Task<decimal> GetBalanceAsync(
        Guid supplierId,
        Guid currencyId);

    Task<SupplierStatementDto> GetStatementAsync(
    Guid supplierId,
    Guid currencyId,
    DateTime? fromDate,
    DateTime? toDate);
}