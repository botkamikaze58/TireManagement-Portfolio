using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class GoodsReceivedNoteService : IGoodsReceivedNoteService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;
    private readonly IInventoryService _inventory;

    public GoodsReceivedNoteService(
        IUnitOfWork unit,
        IMapper mapper,
        IInventoryService inventory)
    {
        _unit = unit;
        _mapper = mapper;
        _inventory = inventory;
    }

    public async Task<List<GoodsReceivedNoteDto>> GetAllAsync(Guid? purchaseInvoiceId = null)
    {
        var notes = _unit.GoodsReceivedNotes.GetQueryable().Where(note => !note.IsDeleted);
        if (purchaseInvoiceId.HasValue)
            notes = notes.Where(note => note.PurchaseInvoiceId == purchaseInvoiceId.Value);
        return await notes.OrderByDescending(note => note.CreatedDate)
            .ProjectTo<GoodsReceivedNoteDto>(_mapper.ConfigurationProvider).ToListAsync();
    }

    public async Task<GoodsReceivedNoteDto?> GetByIdAsync(Guid id)
    {
        return await _unit.GoodsReceivedNotes.GetQueryable()
            .Where(note => note.Id == id && !note.IsDeleted)
            .ProjectTo<GoodsReceivedNoteDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
    }

    public async Task<Guid> CreateAsync(GoodsReceivedNoteCreateDto model)
    {
        await ValidateAsync(model);
        var details = _mapper.Map<GoodsReceivedNoteDetails>(model);
        details.Lines = details.Lines.Where(line => line.Quantity > 0).ToList();
        var number = "GRN-" + Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
        var note = _unit.GoodsReceivedNotes.Create(details, number);
        await _unit.GoodsReceivedNotes.AddAsync(note);
        await _unit.SaveAsync();
        return note.Id;
    }

    public async Task UpdateAsync(GoodsReceivedNoteUpdateDto model)
    {
        var note = await FindNoteAsync(model.Id);
        if (note.PurchaseInvoiceId != model.PurchaseInvoiceId)
            throw new InvalidOperationException("The purchase invoice cannot be changed on an existing GRN.");
        await ValidateAsync(model);
        var details = _mapper.Map<GoodsReceivedNoteDetails>(model);
        details.Lines = details.Lines.Where(line => line.Quantity > 0).ToList();
        _unit.GoodsReceivedNotes.UpdateDraft(note, details);
        await _unit.SaveAsync();
    }

    private async Task<PurchaseInvoice> ValidateAsync(GoodsReceivedNoteCreateDto model)
    {
        if (model.ReceivedDate == default || model.ReceivedDate.Date > DateTime.Today)
            throw new InvalidOperationException("Enter a receipt date that is not in the future.");
        if (string.IsNullOrWhiteSpace(model.ReceivedBy) || model.ReceivedBy.Length > 150 ||
            model.DeliveryReference?.Length > 100 || model.Notes?.Length > 1000)
            throw new InvalidOperationException("Enter who received the goods and keep the text within the displayed limits.");
        if (model.Lines == null || !model.Lines.Any(line => line.Quantity > 0))
            throw new InvalidOperationException("Enter a received quantity for at least one product.");
        if (model.Lines.Any(line => line.Quantity < 0 || line.Quantity > 999999999 || decimal.Round(line.Quantity, 3) != line.Quantity))
            throw new InvalidOperationException("Quantities must be non-negative and use up to three decimal places.");
        if (model.Lines.Select(line => line.PurchaseInvoiceDetailId).Distinct().Count() != model.Lines.Count)
            throw new InvalidOperationException("An invoice line cannot appear twice on the same GRN.");

        var invoice = await _unit.PurchaseInvoices.GetWithDetailsAsync(model.PurchaseInvoiceId);
        if (invoice == null || invoice.Status != PurchaseInvoiceStatus.Posted)
            throw new InvalidOperationException("Post the purchase invoice before receiving goods.");
        var warehouseExists = await _unit.Warehouses.ExistsAsync(warehouse =>
            warehouse.Id == model.WarehouseId && warehouse.IsActive && !warehouse.IsDeleted);
        if (!warehouseExists)
            throw new InvalidOperationException("Select an active receiving warehouse.");

        foreach (var receivedLine in model.Lines)
        {
            var invoiceLine = invoice.Details.SingleOrDefault(line => line.Id == receivedLine.PurchaseInvoiceDetailId);
            if (invoiceLine == null)
                throw new InvalidOperationException("A received product does not belong to this purchase invoice.");
            if (receivedLine.Quantity > invoiceLine.Quantity - invoiceLine.ReceivedQuantity)
                throw new InvalidOperationException($"Received quantity for '{invoiceLine.Product.NameEn}' exceeds the remaining quantity ({invoiceLine.Quantity - invoiceLine.ReceivedQuantity:#,##0.###}).");
            if (receivedLine.Quantity > 0 && (!invoiceLine.Product.IsActive || invoiceLine.Product.IsDeleted))
                throw new InvalidOperationException("An inactive product cannot be received.");
        }
        return invoice;
    }

    public async Task ConfirmAsync(Guid id)
    {
        await _unit.BeginTransactionAsync();
        try
        {
            var note = await FindNoteAsync(id);
            if (note.Status != GoodsReceivedNoteStatus.Draft)
                throw new InvalidOperationException("This GRN has already been confirmed.");
            var validationModel = new GoodsReceivedNoteCreateDto
            {
                PurchaseInvoiceId = note.PurchaseInvoiceId, WarehouseId = note.WarehouseId,
                ReceivedDate = note.ReceivedDate, ReceivedBy = note.ReceivedBy,
                DeliveryReference = note.DeliveryReference, Notes = note.Notes,
                Lines = note.Lines.Select(line => new GoodsReceivedNoteLineCreateDto
                {
                    PurchaseInvoiceDetailId = line.PurchaseInvoiceDetailId, Quantity = line.Quantity
                }).ToList()
            };
            var invoice = await ValidateAsync(validationModel);
            foreach (var line in note.Lines)
            {
                var invoiceLine = invoice.Details.Single(item => item.Id == line.PurchaseInvoiceDetailId);
                _unit.PurchaseInvoices.ReceiveLine(invoiceLine, line.Quantity);
            }
            _unit.GoodsReceivedNotes.Confirm(note);

            foreach (var line in note.Lines)
            {
                var invoiceLine = invoice.Details.Single(item => item.Id == line.PurchaseInvoiceDetailId);
                await _inventory.AddStockAsync(note.WarehouseId, invoiceLine.ProductId, line.Quantity,
                    invoiceLine.UnitCost, StockTransactionType.GoodsReceipt, note.Id, note.Number,
                    $"Purchase invoice {invoice.InvoiceNumber}");
            }
            await _unit.CommitTransactionAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            await _unit.RollbackTransactionAsync();
            throw new InvalidOperationException("Stock or received quantities changed while confirming. Reload the GRN and check the remaining quantities.");
        }
        catch
        {
            await _unit.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var note = await FindNoteAsync(id);
        _unit.GoodsReceivedNotes.DeleteDraft(note);
        await _unit.SaveAsync();
    }

    private async Task<GoodsReceivedNote> FindNoteAsync(Guid id)
    {
        return await _unit.GoodsReceivedNotes.GetWithLinesAsync(id)
            ?? throw new InvalidOperationException("GRN not found.");
    }
}
