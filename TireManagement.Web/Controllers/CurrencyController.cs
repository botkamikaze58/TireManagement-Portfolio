using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Currency;

namespace TireManagement.Web.Controllers;

public class CurrencyController : Controller
{
	private readonly ICurrencyService _service;

	public CurrencyController(ICurrencyService service)
	{
		_service = service;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _service.GetAllAsync());
	}

	[HttpGet]
	public IActionResult Create()
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CurrencyCreateDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.CreateAsync(model);
			TempData["Success"] = "Currency created successfully.";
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
	public async Task<IActionResult> Edit(CurrencyUpdateDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.UpdateAsync(model);
			TempData["Success"] = "Currency updated successfully.";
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
			TempData["Success"] = "Currency deleted successfully.";
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Index");
	}
}
