using System;
using System.Threading.Tasks;
using TireManagement.BLL.VModels.Customers;

namespace TireManagement.BLL.Services.Abstraction;

public interface ICustomerAccountService
{
    Task AddSaleAsync(
        Guid customerId,
        Guid currencyId,
        decimal exchangeRate,
        decimal amount,
        Guid invoiceId,
        string invoiceNumber);

    Task AddPaymentAsync(
        Guid customerId,
        Guid currencyId,
        decimal exchangeRate,
        decimal amount,
        Guid paymentId,
        string paymentNumber);

    Task<decimal> GetBalanceAsync(
        Guid customerId,
        Guid currencyId);

    Task<CustomerStatementDto> GetStatementAsync(
        Guid customerId,
        Guid currencyId,
        DateTime? fromDate,
        DateTime? toDate);
}
