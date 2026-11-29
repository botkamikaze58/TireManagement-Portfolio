using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Entities;

namespace TireManagement.Web.Controllers;

public class SupplierAccountController : Controller
{
	private readonly ISupplierAccountService _service;

	private readonly ISupplierService _partyService;
	private readonly ICurrencyService _currencyService;

	public SupplierAccountController(ISupplierAccountService service, ISupplierService partyService, ICurrencyService currencyService)
	{
		_service = service;
		_partyService = partyService;
		_currencyService = currencyService;
	}

	[HttpGet]
	public async Task<IActionResult> Statement(Guid? supplierId, Guid? currencyId, DateTime? fromDate, DateTime? toDate)
	{
		await LoadListsAsync();
		if (!supplierId.HasValue || !currencyId.HasValue)
		{
			return View();
		}
		return View(await _service.GetStatementAsync(supplierId.Value, currencyId.Value, fromDate, toDate));
	}

	private async Task LoadListsAsync()
	{
		var suppliers = (await _partyService.GetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.NameEn).ToList();
		var currencies = (await _currencyService.GetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.Code).ToList();
		ViewBag.Suppliers = new SelectList(suppliers, "Id", "NameEn");
		ViewBag.Currencies = new SelectList(currencies, "Id", "Code");
	}
}
