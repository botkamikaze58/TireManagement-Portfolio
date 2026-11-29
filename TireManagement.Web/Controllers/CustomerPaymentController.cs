using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Customers;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Customers;

namespace TireManagement.Web.Controllers;

public class CustomerPaymentController : Controller
{
	private readonly ICustomerPaymentService _service;

	private readonly ICustomerService _partyService;
	private readonly ICurrencyService _currencyService;

	public CustomerPaymentController(ICustomerPaymentService service, ICustomerService partyService, ICurrencyService currencyService)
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
		CustomerPaymentCreateDto model = new CustomerPaymentCreateDto
		{
			PaymentDate = DateTime.Today,
			ExchangeRate = 1m,
			PaymentMethod = PaymentMethod.Cash
		};
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CustomerPaymentCreateDto model)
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
			TempData["Success"] = "PaymentPostedSuccess";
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
			TempData["Success"] = "PaymentCancelledSuccess";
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
		bool isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");
		var customers = (await _partyService.GetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.NameEn).ToList();
		var currencies = (await _currencyService.GetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.Code).ToList();
		ViewBag.Customers = new SelectList(customers, "Id", "NameEn");
		ViewBag.Currencies = new SelectList(currencies, "Id", "Code");
		ViewBag.PaymentMethods = new SelectList(Enum.GetValues<PaymentMethod>());
	}
}

