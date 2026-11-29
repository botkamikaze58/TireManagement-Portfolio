using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

// Called inside the finance confirmation transaction; never commits independently.
public class MoneyPaymentService : IMoneyPaymentService
{
    private readonly IUnitOfWork _unit;
    private readonly ICustomerAccountService _customers;
    private readonly ISupplierAccountService _suppliers;

    public MoneyPaymentService(IUnitOfWork unit, ICustomerAccountService customers, ISupplierAccountService suppliers)
    {
        _unit = unit;
        _customers = customers;
        _suppliers = suppliers;
    }

    public async Task ValidateAsync(TransactionDetails details, Guid companyId)
    {
        if (!details.CustomerId.HasValue && !details.SupplierId.HasValue)
        {
            if (details.SalesInvoiceId.HasValue || details.PurchaseInvoiceId.HasValue)
            {
                throw new InvalidOperationException("Select the customer or supplier for this invoice.");
            }
            return;
        }

        if (details.CustomerId.HasValue && details.SupplierId.HasValue)
        {
            throw new InvalidOperationException("A payment cannot belong to both a customer and a supplier.");
        }

        var amount = details.Lines.Sum(line => line.Debit);
        if (details.Lines.Count != 2 || amount <= 0 ||
            amount != details.Lines.Sum(line => line.Credit) ||
            decimal.Round(amount, 2) != amount)
        {
            throw new InvalidOperationException("Payments require a positive amount with at most two decimal places.");
        }

        var accountIds = details.Lines.Select(line => line.AccountId).ToList();
        var accounts = await _unit.Accounts.GetQueryable()
            .Where(account => accountIds.Contains(account.Id) && account.CompanyId == companyId)
            .ToListAsync();
        var bank = accounts.SingleOrDefault(account => account.CashBankAccountId.HasValue);
        var other = accounts.SingleOrDefault(account => !account.CashBankAccountId.HasValue);
        if (bank == null || other == null)
        {
            throw new InvalidOperationException("A payment must use one cash/bank account and one payment account.");
        }

        var bankLine = details.Lines.Single(line => line.AccountId == bank.Id);
        if (details.CustomerId.HasValue)
        {
            if (bankLine.Debit != amount || other.AccountType != AccountType.Asset || details.PurchaseInvoiceId.HasValue)
            {
                throw new InvalidOperationException("Customer payments must add money to the selected cash/bank account.");
            }
            var customer = await _unit.Customers.GetByIdAsync(details.CustomerId.Value);
            if (customer == null || customer.IsDeleted || !customer.IsActive)
            {
                throw new InvalidOperationException("Select an active customer.");
            }

            if (details.SalesInvoiceId.HasValue)
            {
                var invoice = await _unit.SalesInvoices.GetByIdAsync(details.SalesInvoiceId.Value);
                if (invoice == null || invoice.IsDeleted || invoice.Status != SalesInvoiceStatus.Posted ||
                    invoice.CompanyId != companyId || invoice.CustomerId != customer.Id || invoice.CurrencyId != details.CurrencyId)
                {
                    throw new InvalidOperationException("Select a posted sales invoice for this customer in the same currency.");
                }
                if (amount > invoice.GrandTotal - invoice.PaidAmount)
                {
                    throw new InvalidOperationException("Payment exceeds the unpaid amount of the sales invoice.");
                }
            }
        }
        else
        {
            if (bankLine.Credit != amount || other.AccountType != AccountType.Liability || details.SalesInvoiceId.HasValue)
            {
                throw new InvalidOperationException("Supplier payments must take money from the selected cash/bank account.");
            }
            var supplier = await _unit.Suppliers.GetByIdAsync(details.SupplierId!.Value);
            if (supplier == null || supplier.IsDeleted || !supplier.IsActive)
            {
                throw new InvalidOperationException("Select an active supplier.");
            }
            if (supplier.CurrencyId != details.CurrencyId)
            {
                throw new InvalidOperationException("The supplier and paying account must use the same currency.");
            }
            if (details.PurchaseInvoiceId.HasValue)
            {
                var invoice = await _unit.PurchaseInvoices.GetByIdAsync(details.PurchaseInvoiceId.Value);
                if (invoice == null || invoice.IsDeleted || invoice.Status != PurchaseInvoiceStatus.Posted ||
                    invoice.CompanyId != companyId || invoice.SupplierId != supplier.Id || invoice.CurrencyId != details.CurrencyId)
                {
                    throw new InvalidOperationException("Select a posted purchase invoice for this supplier in the same currency.");
                }
                if (amount > invoice.GrandTotal - invoice.PaidAmount)
                {
                    throw new InvalidOperationException("Payment exceeds the unpaid amount of the purchase invoice.");
                }
            }
        }
    }

    public async Task RecordAsync(Transaction transaction)
    {
        if (!transaction.CustomerId.HasValue && !transaction.SupplierId.HasValue)
        {
            return;
        }

        var linkedBankId = await _unit.Accounts.GetQueryable()
            .Where(account => transaction.Lines.Select(line => line.AccountId).Contains(account.Id) &&
                account.CashBankAccountId.HasValue)
            .Select(account => account.CashBankAccountId!.Value)
            .SingleAsync();
        var bank = (await _unit.CashBankAccounts.GetByIdAsync(linkedBankId))!;
        var method = bank.AccountType == CashBankAccountType.BankAccount ? PaymentMethod.Bank : PaymentMethod.Cash;
        var amount = transaction.TotalDebit;

        // Reuse the finance transaction ID as the voucher ID. Its primary key
        // and the finance row version prevent recording the payment twice.
        if (transaction.CustomerId.HasValue)
        {
            var payment = new CustomerPayment
            {
                Id = transaction.Id,
                PaymentNumber = "CP-M-" + transaction.Id.ToString("N"),
                PaymentDate = transaction.EntryDate,
                CustomerId = transaction.CustomerId.Value,
                CurrencyId = transaction.CurrencyId,
                ExchangeRate = 1,
                Amount = amount,
                BaseCurrencyAmount = amount,
                PaymentMethod = method,
                ReferenceNumber = transaction.Number,
                Notes = transaction.Description,
                Status = CustomerPaymentStatus.Posted
            };
            await _unit.CustomerPayments.AddAsync(payment);
            await _customers.AddPaymentAsync(payment.CustomerId, payment.CurrencyId, 1, amount, payment.Id, payment.PaymentNumber);
            if (transaction.SalesInvoiceId.HasValue)
            {
                var invoice = (await _unit.SalesInvoices.GetByIdAsync(transaction.SalesInvoiceId.Value))!;
                _unit.SalesInvoices.RecordPayment(invoice, amount);
            }
        }
        else
        {
            var payment = new SupplierPayment
            {
                Id = transaction.Id,
                PaymentNumber = "SP-M-" + transaction.Id.ToString("N"),
                PaymentDate = transaction.EntryDate,
                SupplierId = transaction.SupplierId!.Value,
                CurrencyId = transaction.CurrencyId,
                ExchangeRate = 1,
                Amount = amount,
                BaseCurrencyAmount = amount,
                PaymentMethod = method,
                ReferenceNumber = transaction.Number,
                Notes = transaction.Description,
                Status = SupplierPaymentStatus.Posted
            };
            await _unit.SupplierPayments.AddAsync(payment);
            await _suppliers.AddPaymentAsync(payment.SupplierId, payment.CurrencyId, 1, amount, payment.Id, payment.PaymentNumber);
            if (transaction.PurchaseInvoiceId.HasValue)
            {
                var invoice = (await _unit.PurchaseInvoices.GetByIdAsync(transaction.PurchaseInvoiceId.Value))!;
                _unit.PurchaseInvoices.RecordPayment(invoice, amount);
            }
        }
    }

    public async Task RecordReversalAsync(Transaction original, Transaction reversal)
    {
        var amount = original.TotalDebit;
        if (original.CustomerId.HasValue)
        {
            var payment = await _unit.CustomerPayments.GetByIdAsync(original.Id);
            if (payment == null || payment.IsDeleted || payment.Status != CustomerPaymentStatus.Posted ||
                payment.CustomerId != original.CustomerId.Value || payment.CurrencyId != original.CurrencyId ||
                payment.Amount != amount)
            {
                throw new InvalidOperationException("The original customer payment record could not be verified.");
            }

            if (original.SalesInvoiceId.HasValue)
            {
                var invoice = await _unit.SalesInvoices.GetByIdAsync(original.SalesInvoiceId.Value)
                    ?? throw new InvalidOperationException("The linked sales invoice was not found.");
                _unit.SalesInvoices.ReversePayment(invoice, amount);
            }

            var balance = await _customers.GetBalanceAsync(payment.CustomerId, payment.CurrencyId);
            await _unit.CustomerTransactions.AddAsync(new CustomerTransaction
            {
                CustomerId = payment.CustomerId,
                CurrencyId = payment.CurrencyId,
                ExchangeRate = payment.ExchangeRate,
                TransactionDate = DateTime.UtcNow,
                TransactionType = CustomerTransactionType.PaymentReversal,
                Debit = amount,
                Balance = balance + amount,
                ReferenceType = "PaymentReversal",
                ReferenceId = reversal.Id,
                ReferenceNumber = reversal.Number,
                Notes = reversal.ReversalReason
            });
            return;
        }

        var supplierPayment = await _unit.SupplierPayments.GetByIdAsync(original.Id);
        if (supplierPayment == null || supplierPayment.IsDeleted || supplierPayment.Status != SupplierPaymentStatus.Posted ||
            supplierPayment.SupplierId != original.SupplierId || supplierPayment.CurrencyId != original.CurrencyId ||
            supplierPayment.Amount != amount)
        {
            throw new InvalidOperationException("The original supplier payment record could not be verified.");
        }

        if (original.PurchaseInvoiceId.HasValue)
        {
            var invoice = await _unit.PurchaseInvoices.GetByIdAsync(original.PurchaseInvoiceId.Value)
                ?? throw new InvalidOperationException("The linked purchase invoice was not found.");
            _unit.PurchaseInvoices.ReversePayment(invoice, amount);
        }

        var supplierBalance = await _suppliers.GetBalanceAsync(supplierPayment.SupplierId, supplierPayment.CurrencyId);
        await _unit.SupplierTransactions.AddAsync(new SupplierTransaction
        {
            SupplierId = supplierPayment.SupplierId,
            CurrencyId = supplierPayment.CurrencyId,
            ExchangeRate = supplierPayment.ExchangeRate,
            TransactionDate = DateTime.UtcNow,
            TransactionType = SupplierTransactionType.PaymentReversal,
            Credit = amount,
            Balance = supplierBalance + amount,
            ReferenceType = "PaymentReversal",
            ReferenceId = reversal.Id,
            ReferenceNumber = reversal.Number,
            Notes = reversal.ReversalReason
        });
    }

    public async Task<List<MoneyInvoiceDto>> GetInvoicesAsync(Guid? customerId, Guid? supplierId, Guid currencyId)
    {
        var companyId = await FinanceCompanyLookup.GetCompanyIdAsync(_unit);
        if (customerId.HasValue && !supplierId.HasValue)
        {
            return await _unit.SalesInvoices.GetQueryable()
                .Where(invoice => invoice.CompanyId == companyId && invoice.CustomerId == customerId &&
                    invoice.CurrencyId == currencyId && invoice.Status == SalesInvoiceStatus.Posted &&
                    invoice.GrandTotal > invoice.PaidAmount)
                .OrderByDescending(invoice => invoice.InvoiceDate)
                .Select(invoice => new MoneyInvoiceDto
                {
                    Id = invoice.Id, Number = invoice.InvoiceNumber,
                    RemainingAmount = invoice.GrandTotal - invoice.PaidAmount
                })
                .ToListAsync();
        }
        if (supplierId.HasValue && !customerId.HasValue)
        {
            return await _unit.PurchaseInvoices.GetQueryable()
                .Where(invoice => invoice.CompanyId == companyId && invoice.SupplierId == supplierId &&
                    invoice.CurrencyId == currencyId && invoice.Status == PurchaseInvoiceStatus.Posted &&
                    invoice.GrandTotal > invoice.PaidAmount)
                .OrderByDescending(invoice => invoice.InvoiceDate)
                .Select(invoice => new MoneyInvoiceDto
                {
                    Id = invoice.Id, Number = invoice.InvoiceNumber,
                    RemainingAmount = invoice.GrandTotal - invoice.PaidAmount
                })
                .ToListAsync();
        }

        return new List<MoneyInvoiceDto>();
    }
}
