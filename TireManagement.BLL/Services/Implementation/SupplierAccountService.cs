using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Suppliers;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class SupplierAccountService
    : ISupplierAccountService
{
    private readonly IUnitOfWork _unit;

    public SupplierAccountService(
        IUnitOfWork unit)
    {
        _unit = unit;
    }

    public async Task AddPurchaseAsync(
    Guid supplierId,
    Guid currencyId,
    decimal exchangeRate,
    decimal amount,
    Guid invoiceId,
    string invoiceNumber)
    {
        if (amount <= 0)
            throw new InvalidOperationException(
                "Amount must be greater than zero.");

        var balance =
            await GetBalanceAsync(
                supplierId,
                currencyId);

        var transaction =
            new SupplierTransaction
            {
                Id = Guid.NewGuid(),

                SupplierId = supplierId,

                CurrencyId = currencyId,

                ExchangeRate = exchangeRate,

                TransactionDate = DateTime.UtcNow,

                TransactionType =
                    SupplierTransactionType.PurchaseInvoice,

                Debit = 0,

                Credit = amount,

                Balance = balance + amount,

                ReferenceType = "PurchaseInvoice",

                ReferenceId = invoiceId,

                ReferenceNumber = invoiceNumber,

                CreatedDate = DateTime.UtcNow,

                IsDeleted = false
            };

        await _unit.SupplierTransactions
            .AddAsync(transaction);
    }

    public async Task AddPaymentAsync(
    Guid supplierId,
    Guid currencyId,
    decimal exchangeRate,
    decimal amount,
    Guid paymentId,
    string paymentNumber)
    {
        if (amount <= 0)
            throw new InvalidOperationException(
                "Amount must be greater than zero.");

        var balance =
            await GetBalanceAsync(
                supplierId,
                currencyId);

        if (amount > balance)
        {
            throw new InvalidOperationException(
                "Payment amount cannot exceed supplier balance.");
        }

        var transaction =
            new SupplierTransaction
            {
                Id = Guid.NewGuid(),

                SupplierId = supplierId,

                CurrencyId = currencyId,

                ExchangeRate = exchangeRate,

                TransactionDate = DateTime.UtcNow,

                TransactionType =
                    SupplierTransactionType.Payment,

                Debit = amount,

                Credit = 0,

                Balance = balance - amount,

                ReferenceType = "SupplierPayment",

                ReferenceId = paymentId,

                ReferenceNumber = paymentNumber,

                CreatedDate = DateTime.UtcNow,

                IsDeleted = false
            };

        await _unit.SupplierTransactions
            .AddAsync(transaction);
    }

    public async Task<decimal> GetBalanceAsync(
    Guid supplierId,
    Guid currencyId)
    {
        var transactions =
            await _unit.SupplierTransactions
                .GetQueryable()
                .Where(x =>
                    x.SupplierId == supplierId &&
                    x.CurrencyId == currencyId &&
                    !x.IsDeleted)
                .ToListAsync();

        return transactions.Sum(x =>
            x.Credit - x.Debit);
    }

    public async Task<SupplierStatementDto>
    GetStatementAsync(
        Guid supplierId,
        Guid currencyId,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query =
            _unit.SupplierTransactions
                .GetQueryable()
                .Where(x =>
                    x.SupplierId == supplierId &&
                    x.CurrencyId == currencyId &&
                    !x.IsDeleted);

        var openingBalance = 0m;

        if (fromDate.HasValue)
        {
            openingBalance =
                await query
                    .Where(x =>
                        x.TransactionDate <
                        fromDate.Value)
                    .SumAsync(x =>
                        x.Credit - x.Debit);
        }

        var transactionsQuery =
            query.AsQueryable();

        if (fromDate.HasValue)
        {
            transactionsQuery =
                transactionsQuery.Where(x =>
                    x.TransactionDate >=
                    fromDate.Value);
        }

        if (toDate.HasValue)
        {
            var endDate =
                toDate.Value.Date.AddDays(1);

            transactionsQuery =
                transactionsQuery.Where(x =>
                    x.TransactionDate < endDate);
        }

        var transactions =
            await transactionsQuery
                .OrderBy(x => x.TransactionDate)
                .ThenBy(x => x.CreatedDate)
                .ToListAsync();

        var supplier =
            await _unit.Suppliers
                .GetQueryable()
                .FirstAsync(x =>
                    x.Id == supplierId);

        var currency =
            await _unit.Currencies
                .GetQueryable()
                .FirstAsync(x =>
                    x.Id == currencyId);

        var balance =
            openingBalance;

        var lines =
            new List<SupplierStatementLineDto>();

        foreach (var transaction in transactions)
        {
            balance +=
                transaction.Credit -
                transaction.Debit;

            lines.Add(
                new SupplierStatementLineDto
                {
                    Date =
                        transaction.TransactionDate,

                    TransactionType =
                        transaction.TransactionType
                            .ToString(),

                    ReferenceNumber =
                        transaction.ReferenceNumber
                        ?? string.Empty,

                    Debit =
                        transaction.Debit,

                    Credit =
                        transaction.Credit,

                    Balance =
                        balance,

                    Notes =
                        transaction.Notes
                });
        }

        return new SupplierStatementDto
        {
            SupplierId =
                supplierId,

            SupplierName =
                supplier.NameEn,

            CurrencyId =
                currencyId,

            CurrencyCode =
                currency.Code,

            FromDate =
                fromDate,

            ToDate =
                toDate,

            OpeningBalance =
                openingBalance,

            TotalDebit =
                lines.Sum(x => x.Debit),

            TotalCredit =
                lines.Sum(x => x.Credit),

            ClosingBalance =
                balance,

            Transactions =
                lines
        };
    }
}