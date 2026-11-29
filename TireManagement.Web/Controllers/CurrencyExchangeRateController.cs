using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Currency;

namespace TireManagement.Web.Controllers;

public class CurrencyExchangeRateController : Controller
{
	private readonly ICurrencyExchangeRateService _service;

	private readonly ICurrencyService _currencyService;

	public CurrencyExchangeRateController(ICurrencyExchangeRateService service, ICurrencyService currencyService)
	{
		_service = service;
		_currencyService = currencyService;
	}

	public async Task<IActionResult> Index()
	{
		await LoadCurrenciesAsync();
		return View(await _service.GetAllExchangeRatesAsync());
	}

	[HttpGet]
	public IActionResult Create()
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CurrencyExchangeRateCreateDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.CreateExchangeRateAsync(model);
			TempData["Success"] = "Exchange rate created successfully.";
		}
		catch (Exception ex)
		{
			TempData["Error"] = ex.Message;
		}
		return RedirectToAction("Index");
	}

	[HttpGet]
	public IActionResult Edit(Guid id)
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(CurrencyExchangeRateUpdateDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.UpdateExchangeRateAsync(model);
			TempData["Success"] = "Exchange rate updated successfully.";
		}
		catch (Exception ex)
		{
			TempData["Error"] = ex.Message;
		}
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(Guid id)
	{
		try
		{
			await _service.DeleteExchangeRateAsync(id);
			TempData["Success"] = "Exchange rate deleted successfully.";
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			TempData["Error"] = exception.Message;
		}
		return RedirectToAction("Index");
	}

	private async Task LoadCurrenciesAsync()
	{
		List<CurrencyDto> activeCurrencies = (from currency in await _currencyService.GetAllAsync()
			where currency.IsActive
			orderby currency.Code
			select currency).ToList();
		ViewBag.Currencies = new SelectList(activeCurrencies, "Id", "Code");
	}
}
