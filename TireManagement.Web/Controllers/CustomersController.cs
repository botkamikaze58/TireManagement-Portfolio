using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Customers;

namespace TireManagement.Web.Controllers;

public class CustomersController : Controller
{
	private readonly ICustomerService _customerService;

	public CustomersController(ICustomerService customerService)
	{
		_customerService = customerService;
	}

	public async Task<IActionResult> Index()
	{
		IEnumerable<CustomerDto> customers = await _customerService.GetAllAsync();
		LoadEnums();
		return View(customers);
	}

	public IActionResult Create()
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CreateCustomerDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please enter valid customer information.";
			return RedirectToAction("Index");
		}
		try
		{
			await _customerService.CreateAsync(model);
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
	public async Task<IActionResult> Edit(UpdateCustomerDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please enter valid customer information.";
			return RedirectToAction("Index");
		}
		try
		{
			await _customerService.UpdateAsync(model);
			TempData["Success"] = "UpdateSuccess";
			return RedirectToAction("Index");
		}
		catch (InvalidOperationException ex)
		{
			TempData["Error"] = ex.Message;
			return RedirectToAction("Index");
		}
	}

	public async Task<IActionResult> Details(Guid id)
	{
		var customer = await _customerService.GetByIdAsync(id);
		if (customer == null)
		{
			return NotFound();
		}
		return View(customer);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(Guid id)
	{
		try
		{
			await _customerService.DeleteAsync(id);
			TempData["Success"] = "DeleteSuccess";
		}
		catch (InvalidOperationException ex)
		{
			InvalidOperationException ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Index");
	}

	private void LoadEnums()
	{
		ViewBag.CustomerTypes = new SelectList(Enum.GetValues<CustomerType>());
	}
}
