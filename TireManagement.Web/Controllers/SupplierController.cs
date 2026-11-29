using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Currency;
using TireManagement.BLL.VModels.Purchasing;

namespace TireManagement.Web.Controllers;

public class SupplierController : Controller
{
	private readonly ISupplierService _service;

	private readonly ICurrencyService _currencyService;

	public SupplierController(ISupplierService service, ICurrencyService currencyService)
	{
		_service = service;
		_currencyService = currencyService;
	}

	public async Task<IActionResult> Index()
	{
		IEnumerable<SupplierDto> suppliers = await _service.GetAllAsync();
		await LoadCurrenciesAsync();
		return View(suppliers);
	}

	[HttpGet]
	public IActionResult Create()
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(SupplierCreateDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.CreateAsync(model);
			TempData["Success"] = "Supplier created successfully.";
			return RedirectToAction("Index");
		}
		catch (Exception ex)
		{
			TempData["Error"] = ex.Message;
			return RedirectToAction("Index");
		}
	}

	[HttpGet]
	public IActionResult Edit(Guid id)
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(SupplierUpdateDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.UpdateAsync(model);
			TempData["Success"] = "Supplier updated successfully.";
			return RedirectToAction("Index");
		}
		catch (Exception ex)
		{
			TempData["Error"] = ex.Message;
			return RedirectToAction("Index");
		}
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(Guid id)
	{
		try
		{
			await _service.DeleteAsync(id);
			TempData["Success"] = "Supplier deleted successfully.";
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Index");
	}

	private async Task LoadCurrenciesAsync()
	{
		IEnumerable<CurrencyDto> currencies = await _currencyService.GetAllAsync();
		ViewBag.Currencies = new SelectList(from x in currencies
			where x.IsActive
			orderby x.Code
			select x, "Id", "Code");
	}
}
