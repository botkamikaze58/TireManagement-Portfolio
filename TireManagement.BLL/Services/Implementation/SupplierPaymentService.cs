using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Suppliers;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class SupplierPaymentService
    : ISupplierPaymentService
{
    private readonly IUnitOfWork _unit;
    private readonly ISupplierAccountService
        _supplierAccountService;

    public SupplierPaymentService(
        IUnitOfWork unit,
        ISupplierAccountService supplierAccountService)
    {
        _unit = unit;
        _supplierAccountService =
            supplierAccountService;
    }

    public async Task<Guid> CreateAsync(
        SupplierPaymentCreateDto dto)
    {
        if (dto.Amount <= 0)
            throw new InvalidOperationException(
                "Amount must be greater than zero.");

        if (dto.ExchangeRate <= 0)
            throw new InvalidOperationException(
                "Exchange rate must be greater than zero.");

        var payment =
            new SupplierPayment
            {
                Id = Guid.NewGuid(),

                PaymentNumber =
                    await GeneratePaymentNumberAsync(),

                PaymentDate =
                    dto.PaymentDate,

                SupplierId =
                    dto.SupplierId,

                CurrencyId =
                    dto.CurrencyId,

                ExchangeRate =
                    dto.ExchangeRate,

                Amount =
                    dto.Amount,

                BaseCurrencyAmount =
                    dto.Amount *
                    dto.ExchangeRate,

                PaymentMethod =
                    dto.PaymentMethod,

                ReferenceNumber =
                    dto.ReferenceNumber,

                Notes =
                    dto.Notes,

                Status =
                    SupplierPaymentStatus.Draft,

                CreatedDate =
                    DateTime.UtcNow,

                IsDeleted =
                    false
            };

        await _unit.SupplierPayments
            .AddAsync(payment);

        await _unit.SaveAsync();

        return payment.Id;
    }

    public async Task PostAsync(Guid id)
    {
        await _unit.BeginTransactionAsync();

        try
        {
            var payment =
                await _unit.SupplierPayments
                    .GetQueryable()
                    .FirstOrDefaultAsync(x =>
                        x.Id == id &&
                        !x.IsDeleted);

            if (payment == null)
                throw new InvalidOperationException(
                    "Supplier payment not found.");

            if (payment.Status !=
                SupplierPaymentStatus.Draft)
            {
                throw new InvalidOperationException(
                    "Only draft payments can be posted.");
            }

            await _supplierAccountService
                .AddPaymentAsync(
                    payment.SupplierId,
                    payment.CurrencyId,
                    payment.ExchangeRate,
                    payment.Amount,
                    payment.Id,
                    payment.PaymentNumber);

            payment.Status =
                SupplierPaymentStatus.Posted;

            payment.ModifiedDate =
                DateTime.UtcNow;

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
        var payment =
            await _unit.SupplierPayments
                .GetQueryable()
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    !x.IsDeleted);

        if (payment == null)
            throw new InvalidOperationException(
                "Supplier payment not found.");

        if (payment.Status ==
            SupplierPaymentStatus.Posted)
        {
            throw new InvalidOperationException(
                "Posted payment cannot be cancelled directly.");
        }

        payment.Status =
            SupplierPaymentStatus.Cancelled;

        payment.ModifiedDate =
            DateTime.UtcNow;

        await _unit.SaveAsync();
    }

    public async Task<SupplierPayment?> GetByIdAsync(
        Guid id)
    {
        return await _unit.SupplierPayments
            .GetQueryable()
            .Include(x => x.Supplier)
            .Include(x => x.Currency)
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                !x.IsDeleted);
    }

    public async Task<IEnumerable<SupplierPayment>>
        GetAllAsync()
    {
        return await _unit.SupplierPayments
            .GetQueryable()
            .Include(x => x.Supplier)
            .Include(x => x.Currency)
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x =>
                x.PaymentDate)
            .ToListAsync();
    }

    private async Task<string>
        GeneratePaymentNumberAsync()
    {
        var count =
            await _unit.SupplierPayments
                .GetQueryable()
                .CountAsync();

        return $"SP-{DateTime.UtcNow:yyyyMMdd}-{count + 1:00000}";
    }
}