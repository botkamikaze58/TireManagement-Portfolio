using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Finance;

namespace TireManagement.Web.Controllers;

public class CashBankAccountsController : Controller
{
    private readonly ICashBankAccountService _accounts;
    private readonly ICurrencyService _currencies;
    private readonly IWarehouseService _warehouses;
    private readonly IMapper _mapper;

    public CashBankAccountsController(
        ICashBankAccountService accounts,
        ICurrencyService currencies,
        IWarehouseService warehouses,
        IMapper mapper)
    {
        _accounts = accounts;
        _currencies = currencies;
        _warehouses = warehouses;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        return await ShowIndexAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return await ShowIndexAsync(new CreateCashBankAccountDto());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var account = await _accounts.GetByIdAsync(id);
            if (account == null)
                return NotFound();

            var model = _mapper.Map<UpdateCashBankAccountDto>(account);
            return await ShowIndexAsync(model);
        }
        catch (InvalidOperationException error)
        {
            TempData["Error"] = error.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCashBankAccountDto model)
    {
        if (!ModelState.IsValid)
            return await ShowIndexAsync(model);

        try
        {
            await _accounts.CreateAsync(model);
            TempData["Success"] = "Cash or bank account created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return await ShowIndexAsync(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateCashBankAccountDto model)
    {
        if (!ModelState.IsValid)
            return await ShowIndexAsync(model);

        try
        {
            await _accounts.UpdateAsync(model);
            TempData["Success"] = "Cash or bank account updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return await ShowIndexAsync(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _accounts.DeleteAsync(id);
            TempData["Success"] = "Cash or bank account deleted successfully.";
        }
        catch (InvalidOperationException error)
        {
            TempData["Error"] = error.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ShowIndexAsync(CreateCashBankAccountDto? form = null)
    {
        List<CashBankAccountDto> accounts;
        try
        {
            accounts = await _accounts.GetAllAsync();
        }
        catch (InvalidOperationException error)
        {
            ViewBag.SetupError = error.Message;
            return View("Index", new List<CashBankAccountDto>());
        }

        if (form != null)
        {
            var currencies = await _currencies.GetAllAsync();
            var warehouses = await _warehouses.GetWarehousesAsync();
            ViewBag.Currencies = new SelectList(currencies
                .Where(currency => currency.IsActive || currency.Id == form.CurrencyId), "Id", "Code");
            ViewBag.Warehouses = new SelectList(warehouses
                .Where(warehouse => warehouse.IsActive || warehouse.Id == form.WarehouseId), "Id", "NameEn");
            ViewBag.Form = form;
        }

        return View("Index", accounts);
    }
}
