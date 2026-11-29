using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Suppliers;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.Web.Controllers;

public class SupplierPaymentController : Controller
{
	private readonly ISupplierPaymentService _service;

	private readonly ISupplierService _partyService;
	private readonly ICurrencyService _currencyService;

	public SupplierPaymentController(ISupplierPaymentService service, ISupplierService partyService, ICurrencyService currencyService)
	{
		_service = service;
		_partyService = partyService;
		_currencyService = currencyService;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _service.GetAllAsync());
	}

	public async Task<IActionResult> Create()
	{
		await LoadListsAsync();
		SupplierPaymentCreateDto model = new SupplierPaymentCreateDto
		{
			PaymentDate = DateTime.Today,
			ExchangeRate = 1m
		};
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(SupplierPaymentCreateDto model)
	{
		if (!ModelState.IsValid)
		{
			await LoadListsAsync();
			return View(model);
		}
		try
		{
			return RedirectToAction("Details", new
			{
				id = await _service.CreateAsync(model)
			});
		}
		catch (Exception ex)
		{
			ModelState.AddModelError(string.Empty, ex.Message);
			await LoadListsAsync();
			return View(model);
		}
	}

	public async Task<IActionResult> Details(Guid id)
	{
		var payment = await _service.GetByIdAsync(id);
		if (payment == null)
		{
			return NotFound();
		}
		return View(payment);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Post(Guid id)
	{
		try
		{
			await _service.PostAsync(id);
			TempData["Success"] = "Supplier payment posted successfully.";
			return RedirectToAction("Details", new { id });
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["Error"] = ex2.Message;
			return RedirectToAction("Details", new { id });
		}
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Cancel(Guid id)
	{
		try
		{
			await _service.CancelAsync(id);
			TempData["Success"] = "Supplier payment cancelled successfully.";
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Details", new { id });
	}

	private async Task LoadListsAsync()
	{
		var suppliers = (await _partyService.GetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.NameEn).ToList();
		var currencies = (await _currencyService.GetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.Code).ToList();
		ViewBag.Suppliers = new SelectList(suppliers, "Id", "NameEn");
		ViewBag.Currencies = new SelectList(currencies, "Id", "Code");
		ViewBag.PaymentMethods = new SelectList(Enum.GetValues<PaymentMethod>());
	}
}

