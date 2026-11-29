using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Entities;

namespace TireManagement.Web.Controllers;

public class CustomerAccountController : Controller
{
	private readonly ICustomerAccountService _service;

	private readonly ICustomerService _partyService;
	private readonly ICurrencyService _currencyService;

	public CustomerAccountController(ICustomerAccountService service, ICustomerService partyService, ICurrencyService currencyService)
	{
		_service = service;
		_partyService = partyService;
		_currencyService = currencyService;
	}

	[HttpGet]
	public async Task<IActionResult> Statement(Guid? customerId, Guid? currencyId, DateTime? fromDate, DateTime? toDate)
	{
		await LoadListsAsync(customerId, currencyId);
		if (!customerId.HasValue || !currencyId.HasValue)
		{
			return View();
		}
		return View(await _service.GetStatementAsync(customerId.Value, currencyId.Value, fromDate, toDate));
	}

	private async Task LoadListsAsync(Guid? customerId = null, Guid? currencyId = null)
	{
		bool isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");
		var customers = (await _partyService.GetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.NameEn).ToList();
		var currencies = (await _currencyService.GetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.Code).ToList();
		ViewBag.Customers = new SelectList(customers, "Id", "NameEn", customerId);
		ViewBag.Currencies = new SelectList(currencies, "Id", "Code", currencyId);
	}
}
