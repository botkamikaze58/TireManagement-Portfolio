using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Customers;
using TireManagement.DAL.Entities.Customers;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class CustomerAccountService : ICustomerAccountService
{
    private readonly IUnitOfWork _unit;

    public CustomerAccountService(IUnitOfWork unit)
    {
        _unit = unit;
    }

    public async Task AddSaleAsync(
        Guid customerId,
        Guid currencyId,
        decimal exchangeRate,
        decimal amount,
        Guid invoiceId,
        string invoiceNumber)
    {
        if (amount <= 0)
            throw new InvalidOperationException("Amount must be greater than zero.");

        var balance = await GetBalanceAsync(customerId, currencyId);

        var transaction = new CustomerTransaction
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CurrencyId = currencyId,
            ExchangeRate = exchangeRate,
            TransactionDate = DateTime.UtcNow,
            TransactionType = CustomerTransactionType.SalesInvoice,
            Debit = amount,
            Credit = 0,
            Balance = balance + amount,
            ReferenceType = "SalesInvoice",
            ReferenceId = invoiceId,
            ReferenceNumber = invoiceNumber,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        };

        await _unit.CustomerTransactions.AddAsync(transaction);
    }

    public async Task AddPaymentAsync(
        Guid customerId,
        Guid currencyId,
        decimal exchangeRate,
        decimal amount,
        Guid paymentId,
        string paymentNumber)
    {
        if (amount <= 0)
            throw new InvalidOperationException("Amount must be greater than zero.");

        var balance = await GetBalanceAsync(customerId, currencyId);

        var transaction = new CustomerTransaction
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CurrencyId = currencyId,
            ExchangeRate = exchangeRate,
            TransactionDate = DateTime.UtcNow,
            TransactionType = CustomerTransactionType.Payment,
            Debit = 0,
            Credit = amount,
            Balance = balance - amount,
            ReferenceType = "CustomerPayment",
            ReferenceId = paymentId,
            ReferenceNumber = paymentNumber,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        };

        await _unit.CustomerTransactions.AddAsync(transaction);
    }

    public async Task<decimal> GetBalanceAsync(
        Guid customerId,
        Guid currencyId)
    {
        var transactions = await _unit.CustomerTransactions
            .GetQueryable()
            .Where(x =>
                x.CustomerId == customerId &&
                x.CurrencyId == currencyId &&
                !x.IsDeleted)
            .ToListAsync();

        return transactions.Sum(x => x.Debit - x.Credit);
    }

    public async Task<CustomerStatementDto> GetStatementAsync(
        Guid customerId,
        Guid currencyId,
        DateTime? fromDate,
        DateTime? toDate)
    {
        var query = _unit.CustomerTransactions
            .GetQueryable()
            .Where(x =>
                x.CustomerId == customerId &&
                x.CurrencyId == currencyId &&
                !x.IsDeleted);

        var openingBalance = 0m;

        if (fromDate.HasValue)
        {
            openingBalance = await query
                .Where(x => x.TransactionDate < fromDate.Value)
                .SumAsync(x => x.Debit - x.Credit);
        }

        var transactionsQuery = query.AsQueryable();

        if (fromDate.HasValue)
        {
            transactionsQuery = transactionsQuery.Where(x => x.TransactionDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            var endDate = toDate.Value.Date.AddDays(1);
            transactionsQuery = transactionsQuery.Where(x => x.TransactionDate < endDate);
        }

        var transactions = await transactionsQuery
            .OrderBy(x => x.TransactionDate)
            .ThenBy(x => x.CreatedDate)
            .ToListAsync();

        var customer = await _unit.Customers
            .GetQueryable()
            .FirstAsync(x => x.Id == customerId);

        var currency = await _unit.Currencies
            .GetQueryable()
            .FirstAsync(x => x.Id == currencyId);

        var balance = openingBalance;
        var lines = new List<CustomerStatementLineDto>();

        foreach (var transaction in transactions)
        {
            balance += transaction.Debit - transaction.Credit;

            lines.Add(new CustomerStatementLineDto
            {
                Date = transaction.TransactionDate,
                TransactionType = transaction.TransactionType.ToString(),
                ReferenceNumber = transaction.ReferenceNumber ?? string.Empty,
                Debit = transaction.Debit,
                Credit = transaction.Credit,
                Balance = balance,
                Notes = transaction.Notes
            });
        }

        return new CustomerStatementDto
        {
            CustomerId = customerId,
            CustomerNameEn = customer.NameEn,
            CurrencyId = currencyId,
            CurrencyCode = currency.Code,
            FromDate = fromDate,
            ToDate = toDate,
            OpeningBalance = openingBalance,
            TotalDebit = lines.Sum(x => x.Debit),
            TotalCredit = lines.Sum(x => x.Credit),
            ClosingBalance = balance,
            Transactions = lines
        };
    }
}
