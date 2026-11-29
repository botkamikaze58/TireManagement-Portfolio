using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.Web.Controllers;

public class MoneyController : Controller
{
    private readonly IMoneyService _money;
    private readonly ICashBankAccountService _accounts;
    private readonly IMapper _mapper;
    private readonly ICustomerService _customers;
    private readonly ISupplierService _suppliers;
    private readonly IMoneyPaymentService _payments;

    public MoneyController(IMoneyService money, ICashBankAccountService accounts, IMapper mapper,
        ICustomerService customers, ISupplierService suppliers, IMoneyPaymentService payments)
    {
        _money = money;
        _accounts = accounts;
        _mapper = mapper;
        _customers = customers;
        _suppliers = suppliers;
        _payments = payments;
    }

    public async Task<IActionResult> Index()
    {
        return await ShowIndexAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Create(MoneyAction kind = MoneyAction.Add)
    {
        if (kind != MoneyAction.Add && kind != MoneyAction.Pay && kind != MoneyAction.Transfer)
        {
            return BadRequest();
        }

        return await ShowIndexAsync(new CreateMoneyDto { Action = kind });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var record = await _money.GetByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }

            if (!record.CanEdit)
            {
                return RedirectToAction(nameof(Details), new { id });
            }

            var form = _mapper.Map<UpdateMoneyDto>(record);
            return await ShowIndexAsync(form);
        }
        catch (InvalidOperationException error)
        {
            TempData["Error"] = error.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        return await ShowIndexAsync(viewId: id);
    }

    [HttpGet]
    public async Task<IActionResult> ReversePayment(Guid id)
    {
        return await ShowIndexAsync(reversal: new ReversePaymentDto { TransactionId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReversePayment(ReversePaymentDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var reversalId = await _money.ReversePaymentAsync(model);
                TempData["Success"] = "Payment reversed. The balances have been updated.";
                return RedirectToAction(nameof(Details), new { id = reversalId });
            }
            catch (InvalidOperationException error)
            {
                ModelState.AddModelError(string.Empty, error.Message);
            }
        }

        return await ShowIndexAsync(reversal: model);
    }

    [HttpGet]
    public async Task<IActionResult> Invoices(Guid? customerId, Guid? supplierId, Guid currencyId)
    {
        try
        {
            var invoices = await _payments.GetInvoicesAsync(customerId, supplierId, currencyId);
            return Json(invoices);
        }
        catch (InvalidOperationException error)
        {
            return BadRequest(error.Message);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMoneyDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _money.CreateAsync(model);
                TempData["Success"] = "Draft saved. Confirm it when you are ready to update the balances.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException error)
            {
                ModelState.AddModelError(string.Empty, error.Message);
            }
        }

        return await ShowIndexAsync(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateMoneyDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _money.UpdateAsync(model);
                TempData["Success"] = "Draft updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException error)
            {
                ModelState.AddModelError(string.Empty, error.Message);
            }
        }

        return await ShowIndexAsync(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(Guid id)
    {
        try
        {
            await _money.ConfirmAsync(id);
            TempData["Success"] = "Confirmed. Your cash and bank balances have been updated.";
        }
        catch (InvalidOperationException error)
        {
            TempData["Error"] = error.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _money.DeleteAsync(id);
            TempData["Success"] = "Draft deleted.";
        }
        catch (InvalidOperationException error)
        {
            TempData["Error"] = error.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ShowIndexAsync(CreateMoneyDto? form = null, Guid? viewId = null, ReversePaymentDto? reversal = null)
    {
        try
        {
            var records = await _money.GetAllAsync();
            if (reversal != null)
            {
                var payment = records.Find(item => item.Id == reversal.TransactionId);
                if (payment == null)
                {
                    return NotFound();
                }

                if (payment.CanReversePayment)
                {
                    ViewBag.Reversal = reversal;
                    ViewBag.ReversalPayment = payment;
                }
                else
                {
                    TempData["Error"] = "This payment is no longer eligible for reversal.";
                    return RedirectToAction(nameof(Details), new { id = payment.Id });
                }
            }
            if (form != null)
            {
                var accounts = await _accounts.GetAllAsync();
                ViewBag.Accounts = accounts
                    .Where(account => account.IsActive || account.Id == form.FromAccountId || account.Id == form.ToAccountId)
                    .ToList();
                ViewBag.Form = form;
                var customers = await _customers.GetAllAsync();
                var suppliers = await _suppliers.GetAllAsync();
                ViewBag.Customers = new SelectList(
                    customers.Where(customer => customer.IsActive || customer.Id == form.CustomerId), "Id", "NameEn");
                ViewBag.Suppliers = suppliers
                    .Where(supplier => supplier.IsActive || supplier.Id == form.SupplierId)
                    .ToList();
                var bankId = form.Action == MoneyAction.Add ? form.ToAccountId : form.FromAccountId;
                var currencyId = accounts.FirstOrDefault(account => account.Id == bankId)?.CurrencyId ?? Guid.Empty;
                ViewBag.Invoices = await _payments.GetInvoicesAsync(form.CustomerId, form.SupplierId, currencyId);
            }

            if (viewId.HasValue)
            {
                var record = records.FirstOrDefault(item => item.Id == viewId.Value);
                if (record == null)
                {
                    return NotFound();
                }

                ViewBag.Record = record;
            }

            return View("Index", records);
        }
        catch (InvalidOperationException error)
        {
            ViewBag.SetupError = error.Message;
            return View("Index", new List<MoneyDto>());
        }
    }
}
