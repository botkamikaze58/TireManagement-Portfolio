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

public class CustomerPaymentService : ICustomerPaymentService
{
    private readonly IUnitOfWork _unit;
    private readonly ICustomerAccountService _customerAccountService;

    public CustomerPaymentService(
        IUnitOfWork unit,
        ICustomerAccountService customerAccountService)
    {
        _unit = unit;
        _customerAccountService = customerAccountService;
    }

    public async Task<Guid> CreateAsync(CustomerPaymentCreateDto dto)
    {
        if (dto.Amount <= 0)
            throw new InvalidOperationException("Amount must be greater than zero.");

        if (dto.ExchangeRate <= 0)
            throw new InvalidOperationException("Exchange rate must be greater than zero.");

        var customerExists = await _unit.Customers.ExistsAsync(x => x.Id == dto.CustomerId && !x.IsDeleted && x.IsActive);
        if (!customerExists)
            throw new InvalidOperationException("Customer not found or inactive.");

        var currencyExists = await _unit.Currencies.ExistsAsync(x => x.Id == dto.CurrencyId && x.IsActive);
        if (!currencyExists)
            throw new InvalidOperationException("Currency not found or inactive.");

        var payment = new CustomerPayment
        {
            Id = Guid.NewGuid(),
            PaymentNumber = await GeneratePaymentNumberAsync(),
            PaymentDate = dto.PaymentDate,
            CustomerId = dto.CustomerId,
            CurrencyId = dto.CurrencyId,
            ExchangeRate = dto.ExchangeRate,
            Amount = dto.Amount,
            BaseCurrencyAmount = Math.Round(dto.Amount * dto.ExchangeRate, 2),
            PaymentMethod = dto.PaymentMethod,
            ReferenceNumber = dto.ReferenceNumber,
            Notes = dto.Notes,
            Status = CustomerPaymentStatus.Draft,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        };

        await _unit.CustomerPayments.AddAsync(payment);
        await _unit.SaveAsync();

        return payment.Id;
    }

    public async Task PostAsync(Guid id)
    {
        var payment = await _unit.CustomerPayments.GetByIdAsync(id);
        if (payment == null || payment.IsDeleted)
            throw new InvalidOperationException("Payment voucher not found.");

        if (payment.Status != CustomerPaymentStatus.Draft)
            throw new InvalidOperationException("Only draft payments can be posted.");

        await _unit.BeginTransactionAsync();
        try
        {
            await _customerAccountService.AddPaymentAsync(
                payment.CustomerId,
                payment.CurrencyId,
                payment.ExchangeRate,
                payment.Amount,
                payment.Id,
                payment.PaymentNumber);

            payment.Status = CustomerPaymentStatus.Posted;
            payment.ModifiedDate = DateTime.UtcNow;

            await _unit.SaveAsync();
            await _unit.CommitTransactionAsync();
        }
        catch
        {
            await _unit.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task CancelAsync(Guid id)
    {
        var payment = await _unit.CustomerPayments.GetByIdAsync(id);
        if (payment == null || payment.IsDeleted)
            throw new InvalidOperationException("Payment voucher not found.");

        if (payment.Status == CustomerPaymentStatus.Cancelled)
            throw new InvalidOperationException("Payment is already cancelled.");

        if (payment.Status == CustomerPaymentStatus.Posted)
            throw new InvalidOperationException("Posted payments cannot be cancelled directly.");

        payment.Status = CustomerPaymentStatus.Cancelled;
        payment.ModifiedDate = DateTime.UtcNow;

        await _unit.SaveAsync();
    }

    public async Task<CustomerPayment?> GetByIdAsync(Guid id)
    {
        return await _unit.CustomerPayments
            .GetQueryable()
            .Include(x => x.Customer)
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    public async Task<IEnumerable<CustomerPaymentDto>> GetAllAsync()
    {
        return await _unit.CustomerPayments
            .GetQueryable()
            .Include(x => x.Customer)
            .Include(x => x.Currency)
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.PaymentDate)
            .ThenByDescending(x => x.CreatedDate)
            .Select(x => new CustomerPaymentDto
            {
                Id = x.Id,
                PaymentNumber = x.PaymentNumber,
                PaymentDate = x.PaymentDate,
                CustomerId = x.CustomerId,
                CustomerNameEn = x.Customer.NameEn,
                CurrencyId = x.CurrencyId,
                CurrencyCode = x.Currency.Code,
                ExchangeRate = x.ExchangeRate,
                Amount = x.Amount,
                BaseCurrencyAmount = x.BaseCurrencyAmount,
                PaymentMethod = x.PaymentMethod,
                ReferenceNumber = x.ReferenceNumber,
                Notes = x.Notes,
                Status = x.Status
            })
            .ToListAsync();
    }

    private async Task<string> GeneratePaymentNumberAsync()
    {
        var prefix = "CP-";

        var last = await _unit.CustomerPayments
            .GetQueryable()
            .IgnoreQueryFilters()
            .Where(payment => !payment.PaymentNumber.StartsWith("CP-M-"))
            .OrderByDescending(x => x.CreatedDate)
            .Select(x => x.PaymentNumber)
            .FirstOrDefaultAsync();

        var number = 1;

        if (!string.IsNullOrEmpty(last))
        {
            var raw = last.Replace(prefix, "");
            if (int.TryParse(raw, out var val))
                number = val + 1;
        }

        return $"{prefix}{number:D6}";
    }
}
