using AutoMapper;
using AutoMapper.QueryableExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Sales;
using TireManagement.DAL.Entities.Sales;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class SalesInvoiceService : ISalesInvoiceService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;
    private readonly IInventoryService _inventoryService;
    private readonly ICustomerAccountService _customerAccountService;

    public SalesInvoiceService(
        IUnitOfWork unit,
        IMapper mapper,
        IInventoryService inventoryService,
        ICustomerAccountService customerAccountService)
    {
        _unit = unit;
        _mapper = mapper;
        _inventoryService = inventoryService;
        _customerAccountService = customerAccountService;
    }

    public async Task<IEnumerable<SalesInvoiceDto>> GetAllAsync()
    {
        var invoiceQuery = _unit.SalesInvoices.GetQueryable()
            .Where(invoice => !invoice.IsDeleted)
            .OrderByDescending(invoice => invoice.InvoiceDate)
            .ThenByDescending(invoice => invoice.CreatedDate);

        var invoices = await invoiceQuery
            .ProjectTo<SalesInvoiceDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return invoices;
    }

    public async Task<SalesInvoiceDto?> GetByIdAsync(Guid id)
    {
        var invoiceQuery = _unit.SalesInvoices.GetQueryable()
            .Where(invoice => invoice.Id == id && !invoice.IsDeleted);

        return await invoiceQuery
            .ProjectTo<SalesInvoiceDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<Guid> CreateAsync(SalesInvoiceCreateDto model)
    {
        await ValidateDraftAsync(model);
        var draftDetails = _mapper.Map<SalesInvoiceDraftDetails>(model);
        draftDetails.InvoiceNumber = await GenerateInvoiceNumberAsync();

        var invoice = _unit.SalesInvoices.CreateDraft(draftDetails);
        await _unit.SalesInvoices.AddAsync(invoice);
        await _unit.SaveAsync();
        return invoice.Id;
    }

    public async Task UpdateAsync(SalesInvoiceUpdateDto model)
    {
        var invoice = await _unit.SalesInvoices.GetWithDetailsAsync(model.Id);
        if (invoice == null)
            throw new InvalidOperationException("Sales invoice not found.");

        await ValidateDraftAsync(model);
        var draftDetails = _mapper.Map<SalesInvoiceDraftDetails>(model);
        draftDetails.InvoiceNumber = invoice.InvoiceNumber;
        _unit.SalesInvoices.UpdateDraft(invoice, draftDetails);
        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var invoice = await _unit.SalesInvoices.GetByIdAsync(id);
        if (invoice == null || invoice.IsDeleted)
            throw new InvalidOperationException("Sales invoice not found.");

        _unit.SalesInvoices.DeleteDraft(invoice);
        await _unit.SaveAsync();
    }

    private async Task ValidateDraftAsync(SalesInvoiceCreateDto model)
    {
        ValidateModel(model);
        if (model.IsProforma && model.PaidAmount != 0)
            throw new InvalidOperationException("A proforma invoice cannot record a payment. Set paid amount to zero.");
        if (model.TaxPercent < 0 || model.TaxPercent > 100)
            throw new InvalidOperationException("Invoice tax percentage must be between 0 and 100.");
        if (model.InvoiceDiscount != 0 || model.Details.Any(line => line.DiscountAmount != 0))
            throw new InvalidOperationException("Discounts are not supported on sales invoices.");

        if (!await _unit.Companies.ExistsAsync(company => company.Id == model.CompanyId && !company.IsDeleted))
            throw new InvalidOperationException("Company not found or inactive.");
        if (!await _unit.Customers.ExistsAsync(customer => customer.Id == model.CustomerId && !customer.IsDeleted && customer.IsActive))
            throw new InvalidOperationException("Customer not found or inactive.");
        if (!await _unit.Currencies.ExistsAsync(currency => currency.Id == model.CurrencyId && currency.IsActive))
            throw new InvalidOperationException("Currency not found or inactive.");

        var warehouseIds = model.Details
            .Select(line => line.WarehouseId!.Value)
            .Distinct();

        foreach (var warehouseId in warehouseIds)
        {
            await EnsureWarehouseIsActiveAsync(warehouseId);
        }

        var stockRequests = model.Details.GroupBy(line => new
        {
            line.ProductId,
            WarehouseId = line.WarehouseId!.Value
        });

        foreach (var group in stockRequests)
        {
            var product = await _unit.Products.GetQueryable()
                .FirstOrDefaultAsync(item => item.Id == group.Key.ProductId && !item.IsDeleted && item.IsActive);
            if (product == null)
                throw new InvalidOperationException("Product not found or inactive.");
            if (group.Any(line => line.Quantity <= 0 || line.UnitPrice < 0))
                throw new InvalidOperationException("Invalid quantity, unit price or tax percentage.");
            // Proformas still validate master data and line values, but do not require stock yet.
            if (model.IsProforma)
                continue;

            var availableStock = await _inventoryService.GetAvailableStockAsync(group.Key.WarehouseId, group.Key.ProductId);
            var requestedQuantity = group.Sum(line => line.Quantity);
            if (availableStock < requestedQuantity)
                throw new InvalidOperationException($"Insufficient stock for '{product.NameEn}' in the selected warehouse. Available: {availableStock}, Requested: {requestedQuantity}");
        }
    }

    private async Task EnsureWarehouseIsActiveAsync(Guid warehouseId)
    {
        var warehouseExists = await _unit.Warehouses.ExistsAsync(warehouse =>
            warehouse.Id == warehouseId && warehouse.IsActive && !warehouse.IsDeleted);

        if (!warehouseExists)
            throw new InvalidOperationException("A selected warehouse was not found or is inactive.");
    }

    public async Task PostAsync(Guid id)
    {
        await _unit.BeginTransactionAsync();
        try
        {
            var invoice = await _unit.SalesInvoices
                .GetQueryable()
                .Include(x => x.Details)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (invoice == null)
                throw new InvalidOperationException("Sales invoice not found.");

            if (invoice.Status != SalesInvoiceStatus.Draft)
                throw new InvalidOperationException("Only draft invoices can be posted.");

            if (invoice.IsProforma && invoice.PaidAmount != 0)
                throw new InvalidOperationException("A proforma invoice cannot record a payment.");

            if (!invoice.Details.Any())
                throw new InvalidOperationException("Invoice must contain at least one product.");

            var stockRequests = invoice.Details.GroupBy(line => new
            {
                line.ProductId,
                WarehouseId = line.WarehouseId ?? invoice.WarehouseId
            }).ToList();

            // Check every warehouse/product total before changing any stock.
            foreach (var request in stockRequests)
            {
                await EnsureWarehouseIsActiveAsync(request.Key.WarehouseId);
                var availableStock = await _inventoryService.GetAvailableStockAsync(
                    request.Key.WarehouseId, request.Key.ProductId);
                var requestedQuantity = request.Sum(line => line.Quantity);
                if (availableStock < requestedQuantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for '{request.First().Product.NameEn}' in the selected warehouse. Available: {availableStock}, Requested: {requestedQuantity}");
                }
            }

            foreach (var request in stockRequests)
            {
                var stock = await _inventoryService.GetStockInfoAsync(
                    request.Key.WarehouseId, request.Key.ProductId);
                await _inventoryService.RemoveStockAsync(
                    productId: request.Key.ProductId,
                    warehouseId: request.Key.WarehouseId,
                    quantity: request.Sum(line => line.Quantity),
                    unitCost: stock.AverageCost,
                    transactionType: StockTransactionType.Sale,
                    referenceId: invoice.Id,
                    referenceNumber: invoice.InvoiceNumber);
            }

            // 2. Customer Ledger Account
            await _customerAccountService.AddSaleAsync(
                customerId: invoice.CustomerId,
                currencyId: invoice.CurrencyId,
                exchangeRate: invoice.ExchangeRate,
                amount: invoice.GrandTotal,
                invoiceId: invoice.Id,
                invoiceNumber: invoice.InvoiceNumber);

            // 3. If immediate payment was made (e.g. Cash / Card), record payment in customer account
            if (invoice.PaidAmount > 0)
            {
                await _customerAccountService.AddPaymentAsync(
                    customerId: invoice.CustomerId,
                    currencyId: invoice.CurrencyId,
                    exchangeRate: invoice.ExchangeRate,
                    amount: invoice.PaidAmount,
                    paymentId: invoice.Id,
                    paymentNumber: $"{invoice.InvoiceNumber}-PAY");
            }

            invoice.Status = SalesInvoiceStatus.Posted;
            invoice.IsProforma = false;
            invoice.ModifiedDate = DateTime.UtcNow;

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
        var invoice = await _unit.SalesInvoices
            .GetQueryable()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (invoice == null)
            throw new InvalidOperationException("Sales invoice not found.");

        if (invoice.Status == SalesInvoiceStatus.Cancelled)
            throw new InvalidOperationException("Invoice is already cancelled.");

        if (invoice.Status == SalesInvoiceStatus.Posted)
            throw new InvalidOperationException("Posted invoices cannot be cancelled directly. Use Sales Return instead.");

        invoice.Status = SalesInvoiceStatus.Cancelled;
        invoice.ModifiedDate = DateTime.UtcNow;

        await _unit.SaveAsync();
    }

    private async Task<string> GenerateInvoiceNumberAsync()
    {
        var prefix = "INV-";

        var lastInvoice = await _unit.SalesInvoices
            .GetQueryable()
            .OrderByDescending(x => x.CreatedDate)
            .Select(x => x.InvoiceNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;

        if (!string.IsNullOrWhiteSpace(lastInvoice))
        {
            var numberPart = lastInvoice.Replace(prefix, "");
            if (int.TryParse(numberPart, out var current))
                nextNumber = current + 1;
        }

        return $"{prefix}{nextNumber:000000}";
    }

    private static void ValidateModel(SalesInvoiceCreateDto model)
    {
        if (model.CompanyId == Guid.Empty)
            throw new InvalidOperationException("Company is required.");

        if (model.CustomerId == Guid.Empty)
            throw new InvalidOperationException("Customer is required.");

        if (model.CurrencyId == Guid.Empty)
            throw new InvalidOperationException("Currency is required.");

        if (model.Details == null || model.Details.Count == 0)
            throw new InvalidOperationException("Invoice must contain at least one product.");

        if (model.Details.Any(line => !line.WarehouseId.HasValue || line.WarehouseId == Guid.Empty))
            throw new InvalidOperationException("Select a warehouse for each product.");
    }
}
