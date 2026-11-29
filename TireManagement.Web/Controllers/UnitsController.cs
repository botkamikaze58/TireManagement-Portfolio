using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Units;

namespace TireManagement.Web.Controllers;

public class UnitsController : Controller
{
	private readonly IUnitService _service;

	public UnitsController(IUnitService service)
	{
		_service = service;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _service.GetAllAsync());
	}

	public IActionResult Create()
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CreateUnitDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.CreateAsync(model);
			TempData["Success"] = "CreateSuccess";
			return RedirectToAction("Index");
		}
		catch (InvalidOperationException ex)
		{
			TempData["Error"] = ex.Message;
			return RedirectToAction("Index");
		}
	}

	public async Task<IActionResult> Edit(Guid id)
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(UpdateUnitDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.UpdateAsync(model);
			TempData["Success"] = "UpdateSuccess";
			return RedirectToAction("Index");
		}
		catch (InvalidOperationException ex)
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
			TempData["Success"] = "DeleteSuccess";
		}
		catch (InvalidOperationException ex)
		{
			InvalidOperationException ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Index");
	}
}
