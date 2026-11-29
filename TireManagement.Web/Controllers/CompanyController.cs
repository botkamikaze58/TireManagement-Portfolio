using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Company;
using TireManagement.BLL.VModels.Currency;

namespace TireManagement.Web.Controllers;

public class CompanyController : Controller
{
	private readonly ICompanyService _service;

	private readonly ICurrencyService _currencyService;

	public CompanyController(ICompanyService service, ICurrencyService currencyService)
	{
		_service = service;
		_currencyService = currencyService;
	}

	public async Task<IActionResult> Index()
	{
		IEnumerable<CompanyDto> companies = await _service.GetAllAsync();
		await LoadCurrenciesAsync();
		return View(companies);
	}

	[HttpGet]
	public IActionResult Create()
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CompanyCreateDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.CreateAsync(model);
			TempData["Success"] = "Company created successfully.";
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
	public async Task<IActionResult> Edit(CompanyUpdateDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.UpdateAsync(model);
			TempData["Success"] = "Company updated successfully.";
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
			TempData["Success"] = "Company deleted successfully.";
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
