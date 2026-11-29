using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.DAL.Entities.Purchasing;

namespace TireManagement.Web.Controllers;

public class GoodsReceivedNoteController : Controller
{
    private readonly IGoodsReceivedNoteService _receipts;
    private readonly IPurchaseInvoiceService _purchases;
    private readonly IWarehouseService _warehouses;
    private readonly IMapper _mapper;

    public GoodsReceivedNoteController(
        IGoodsReceivedNoteService receipts,
        IPurchaseInvoiceService purchases,
        IWarehouseService warehouses,
        IMapper mapper)
    {
        _receipts = receipts;
        _purchases = purchases;
        _warehouses = warehouses;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(Guid? purchaseInvoiceId)
    {
        var invoices = await _purchases.GetAllAsync();
        ViewBag.Invoices = new SelectList(invoices.Where(invoice =>
            invoice.Status == PurchaseInvoiceStatus.Posted && invoice.Details.Any(line => line.RemainingQuantity > 0)),
            "Id", "InvoiceNumber", purchaseInvoiceId);
        ViewBag.PurchaseInvoiceId = purchaseInvoiceId;
        var notes = await _receipts.GetAllAsync(purchaseInvoiceId);
        return View(notes);
    }

    public async Task<IActionResult> Create(Guid purchaseInvoiceId)
    {
        var invoice = await _purchases.GetByIdAsync(purchaseInvoiceId);
        if (invoice == null) return NotFound();
        if (invoice.Status != PurchaseInvoiceStatus.Posted || !invoice.Details.Any(line => line.RemainingQuantity > 0))
        {
            TempData["Error"] = "Select a posted purchase invoice with goods still to receive.";
            return RedirectToAction(nameof(Index));
        }
        var model = new GoodsReceivedNoteCreateDto
        {
            PurchaseInvoiceId = invoice.Id,
            WarehouseId = invoice.WarehouseId,
            Lines = invoice.Details.Where(line => line.RemainingQuantity > 0)
                .Select(line => new GoodsReceivedNoteLineCreateDto { PurchaseInvoiceDetailId = line.Id }).ToList()
        };
        await LoadFormAsync(model);
        return View("Form", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GoodsReceivedNoteCreateDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var id = await _receipts.CreateAsync(model);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException error) { ModelState.AddModelError("", error.Message); }
        }
        await LoadFormAsync(model);
        return View("Form", model);
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var note = await _receipts.GetByIdAsync(id);
        if (note == null) return NotFound();
        if (note.Status != GoodsReceivedNoteStatus.Draft) return RedirectToAction(nameof(Details), new { id });
        var model = _mapper.Map<GoodsReceivedNoteUpdateDto>(note);
        await LoadFormAsync(model);
        return View("Form", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(GoodsReceivedNoteUpdateDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _receipts.UpdateAsync(model);
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
            catch (InvalidOperationException error) { ModelState.AddModelError("", error.Message); }
        }
        await LoadFormAsync(model);
        return View("Form", model);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var note = await _receipts.GetByIdAsync(id);
        return note == null ? NotFound() : View(note);
    }

    public async Task<IActionResult> Print(Guid id)
    {
        var note = await _receipts.GetByIdAsync(id);
        return note == null ? NotFound() : View(note);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(Guid id)
    {
        try
        {
            await _receipts.ConfirmAsync(id);
            TempData["Success"] = "GRN confirmed. Received goods have been added to stock.";
        }
        catch (InvalidOperationException error) { TempData["Error"] = error.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _receipts.DeleteAsync(id);
            TempData["Success"] = "Draft GRN deleted.";
        }
        catch (InvalidOperationException error) { TempData["Error"] = error.Message; }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadFormAsync(GoodsReceivedNoteCreateDto model)
    {
        ViewBag.Invoice = await _purchases.GetByIdAsync(model.PurchaseInvoiceId);
        var availableWarehouses = await _warehouses.GetWarehousesAsync();
        ViewBag.Warehouses = new SelectList(availableWarehouses.Where(warehouse => warehouse.IsActive), "Id", "NameEn");
        // Include invoice lines omitted from a saved draft so later edits can receive them too.
        if (ViewBag.Invoice is PurchaseInvoiceDto invoice)
        {
            foreach (var line in invoice.Details.Where(line => line.RemainingQuantity > 0))
            {
                if (!model.Lines.Any(item => item.PurchaseInvoiceDetailId == line.Id))
                    model.Lines.Add(new GoodsReceivedNoteLineCreateDto { PurchaseInvoiceDetailId = line.Id });
            }
        }
    }
}
