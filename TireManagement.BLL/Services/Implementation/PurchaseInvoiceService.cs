using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class PurchaseInvoiceService : IPurchaseInvoiceService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IInventoryService _inventoryService;
    private readonly ISupplierAccountService _supplierAccountService;

    public PurchaseInvoiceService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IInventoryService inventoryService,
        ISupplierAccountService supplierAccountService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _inventoryService = inventoryService;
        _supplierAccountService = supplierAccountService;
    }

    public async Task<Dictionary<Guid, decimal>> GetLatestPurchaseCostsAsync(IEnumerable<Guid> productIds)
    {
        var requestedProductIds = productIds.ToArray();
        if (requestedProductIds.Length == 0)
        {
            return new Dictionary<Guid, decimal>();
        }

        var purchaseCosts = await _unitOfWork.PurchaseInvoiceDetails
            .GetQueryable()
            .Where(detail =>
                requestedProductIds.Contains(detail.ProductId) &&
                detail.PurchaseInvoice.Status == PurchaseInvoiceStatus.Posted)
            .OrderByDescending(detail => detail.PurchaseInvoice.InvoiceDate)
            .ThenByDescending(detail => detail.PurchaseInvoice.CreatedDate)
            .Select(detail => new
            {
                detail.ProductId,
                detail.UnitCost
            })
            .ToListAsync();

        return purchaseCosts
            .GroupBy(cost => cost.ProductId)
            .ToDictionary(
            group => group.Key,
            group => group.First().UnitCost);
    }

    public async Task<IEnumerable<PurchaseInvoiceDto>> GetAllAsync()
    {
        var invoiceQuery = _unitOfWork.PurchaseInvoices
            .GetQueryable()
            .Where(invoice => !invoice.IsDeleted)
            .OrderByDescending(invoice => invoice.InvoiceDate)
            .ThenByDescending(invoice => invoice.CreatedDate);

        return await invoiceQuery
            .ProjectTo<PurchaseInvoiceDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<PurchaseInvoiceDto?> GetByIdAsync(Guid id)
    {
        var invoiceQuery = _unitOfWork.PurchaseInvoices
            .GetQueryable()
            .Where(invoice => invoice.Id == id && !invoice.IsDeleted);

        return await invoiceQuery
            .ProjectTo<PurchaseInvoiceDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<Guid> CreateDraftAsync(PurchaseInvoiceCreateDto createDto)
    {
        ValidateInvoiceForm(createDto);
        await EnsureMasterDataIsValidAsync(createDto);
        await CalculateAndValidateInvoiceLinesAsync(createDto.Details);

        var invoiceDetails = _mapper.Map<PurchaseInvoiceDraftDetails>(createDto);
        await EnsureInvoiceNumberIsUniqueAsync(invoiceDetails.InvoiceNumber);

        var invoice = _unitOfWork.PurchaseInvoices.CreateDraft(invoiceDetails);
        await _unitOfWork.PurchaseInvoices.AddAsync(invoice);
        await _unitOfWork.SaveAsync();

        return invoice.Id;
    }

    public async Task UpdateDraftAsync(PurchaseInvoiceUpdateDto updateDto)
    {
        ValidateInvoiceForm(updateDto);

        var invoice = await _unitOfWork.PurchaseInvoices
            .GetWithDetailsAsync(updateDto.Id);

        if (invoice == null)
        {
            throw new InvalidOperationException("Purchase invoice not found.");
        }

        await EnsureMasterDataIsValidAsync(updateDto);
        await CalculateAndValidateInvoiceLinesAsync(updateDto.Details);

        var invoiceDetails = _mapper.Map<PurchaseInvoiceDraftDetails>(updateDto);
        await EnsureInvoiceNumberIsUniqueAsync(invoiceDetails.InvoiceNumber, invoice.Id);

        _unitOfWork.PurchaseInvoices.UpdateDraft(invoice, invoiceDetails);
        await _unitOfWork.SaveAsync();
    }

    public async Task PostAsync(Guid id)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var invoice = await _unitOfWork.PurchaseInvoices
                .GetWithDetailsAsync(id);

            if (invoice == null)
            {
                throw new InvalidOperationException("Purchase invoice not found.");
            }

// Check the invoice state before creating stock and account entries.
            _unitOfWork.PurchaseInvoices.PostInvoice(invoice);

            // Stock is added only when a linked GRN is confirmed.

            await _supplierAccountService.AddPurchaseAsync(
                invoice.SupplierId,
                invoice.CurrencyId,
                1m,
                invoice.GrandTotal,
                invoice.Id,
                invoice.InvoiceNumber);

            await _unitOfWork.SaveAsync();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task CancelAsync(Guid id)
    {
        var invoice = await _unitOfWork.PurchaseInvoices.GetByIdAsync(id);
        if (invoice == null || invoice.IsDeleted)
        {
            throw new InvalidOperationException("Purchase invoice not found.");
        }

        _unitOfWork.PurchaseInvoices.CancelInvoice(invoice);
        await _unitOfWork.SaveAsync();
    }

    private async Task EnsureMasterDataIsValidAsync(PurchaseInvoiceFormDto invoiceForm)
    {
        if (invoiceForm.ShipperId.HasValue)
        {
            var shipperIsActive = await _unitOfWork.Shippers.ExistsAsync(shipper =>
                shipper.Id == invoiceForm.ShipperId && shipper.IsActive && !shipper.IsDeleted);
            if (!shipperIsActive)
                throw new InvalidOperationException("Select an active shipper or leave the shipper empty.");
        }

        var companyExists = await _unitOfWork.Companies.ExistsAsync(company =>
            company.Id == invoiceForm.CompanyId && !company.IsDeleted);

        if (!companyExists)
        {
            throw new InvalidOperationException("Company not found or inactive.");
        }

        var warehouseIsActive = await _unitOfWork.Warehouses.ExistsAsync(warehouse =>
            warehouse.Id == invoiceForm.WarehouseId &&
            warehouse.IsActive &&
            !warehouse.IsDeleted);

        if (!warehouseIsActive)
        {
            throw new InvalidOperationException("Warehouse not found or inactive.");
        }

        var supplierIsActive = await _unitOfWork.Suppliers.ExistsAsync(supplier =>
            supplier.Id == invoiceForm.SupplierId &&
            supplier.IsActive &&
            !supplier.IsDeleted);

        if (!supplierIsActive)
        {
            throw new InvalidOperationException("Supplier not found or inactive.");
        }

        var currencyIsActive = await _unitOfWork.Currencies.ExistsAsync(currency =>
            currency.Id == invoiceForm.CurrencyId && currency.IsActive);

        if (!currencyIsActive)
        {
            throw new InvalidOperationException("Currency not found or inactive.");
        }

        if (invoiceForm.ExchangeRate.HasValue && invoiceForm.ExchangeRate <= 0)
        {
            throw new InvalidOperationException("Exchange rate must be greater than zero.");
        }
    }

    private async Task CalculateAndValidateInvoiceLinesAsync(List<PurchaseInvoiceDetailDto> invoiceLines)
    {
        if (invoiceLines == null || invoiceLines.Count == 0)
        {
            throw new InvalidOperationException("Invoice must contain at least one product.");
        }

        foreach (var invoiceLine in invoiceLines)
        {
            if (invoiceLine.ProductId == Guid.Empty)
            {
                throw new InvalidOperationException("Select a product for every invoice line.");
            }

            if (invoiceLine.Quantity <= 0)
            {
                throw new InvalidOperationException("Product quantity must be greater than zero.");
            }

            if (invoiceLine.UnitCost < 0)
            {
                throw new InvalidOperationException("Unit cost cannot be negative.");
            }

            var productIsActive = await _unitOfWork.Products.ExistsAsync(product =>
                product.Id == invoiceLine.ProductId &&
                product.IsActive &&
                !product.IsDeleted);

            if (!productIsActive)
            {
                throw new InvalidOperationException(
                    $"Product {invoiceLine.ProductId} not found or inactive.");
            }

            var grossAmount = invoiceLine.Quantity * invoiceLine.UnitCost;
            invoiceLine.Total = Math.Round(grossAmount, 2);
        }
    }

    private async Task EnsureInvoiceNumberIsUniqueAsync(string invoiceNumber, Guid? currentInvoiceId = null)
    {
        var number = invoiceNumber.Trim();
        var invoices = _unitOfWork.PurchaseInvoices.GetQueryable().IgnoreQueryFilters();

        if (currentInvoiceId.HasValue)
        {
            var invoiceBeingEditedId = currentInvoiceId.Value;
            invoices = invoices.Where(invoice => invoice.Id != invoiceBeingEditedId);
        }

        var numberAlreadyExists = await invoices.AnyAsync(invoice => invoice.InvoiceNumber == number);

        if (numberAlreadyExists)
        {
            throw new InvalidOperationException("This purchase invoice number already exists. Enter a different number.");
        }
    }
    private static void ValidateInvoiceForm(PurchaseInvoiceFormDto invoiceForm)
    {
        if (string.IsNullOrWhiteSpace(invoiceForm.InvoiceNumber))
        {
            throw new InvalidOperationException("Invoice number is required.");
        }

        if (invoiceForm.InvoiceNumber.Length > 50)
        {
            throw new InvalidOperationException("Invoice number cannot exceed 50 characters.");
        }

        if (invoiceForm.InvoiceDate == default)
        {
            throw new InvalidOperationException("Invoice date is required.");
        }

        if (invoiceForm.CompanyId == Guid.Empty)
        {
            throw new InvalidOperationException("Company is required.");
        }

        if (invoiceForm.WarehouseId == Guid.Empty)
        {
            throw new InvalidOperationException("Warehouse is required.");
        }

        if (invoiceForm.SupplierId == Guid.Empty)
        {
            throw new InvalidOperationException("Supplier is required.");
        }

        if (invoiceForm.CurrencyId == Guid.Empty)
        {
            throw new InvalidOperationException("Currency is required.");
        }
    }
}


