using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Company;
using TireManagement.BLL.VModels.Currency;
using TireManagement.BLL.VModels.Products;
using TireManagement.BLL.VModels.Purchasing;
using TireManagement.BLL.VModels.Warehouses;

namespace TireManagement.Web.Controllers;

public class PurchaseInvoiceController : Controller
{
	private readonly IShipperService _shipperService;
	private readonly IPurchaseInvoiceService _service;

	private readonly IMapper _mapper;

	private readonly ICompanyService _companyService;

	private readonly IWarehouseService _warehouseService;

	private readonly ISupplierService _supplierService;

	private readonly ICurrencyService _currencyService;

	private readonly IProductService _productService;

	public PurchaseInvoiceController(IPurchaseInvoiceService service, IMapper mapper, ICompanyService companyService, IWarehouseService warehouseService, ISupplierService supplierService, ICurrencyService currencyService, IProductService productService, IShipperService shipperService)
	{
		_shipperService = shipperService;
		_service = service;
		_mapper = mapper;
		_companyService = companyService;
		_warehouseService = warehouseService;
		_supplierService = supplierService;
		_currencyService = currencyService;
		_productService = productService;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _service.GetAllAsync());
	}

	[HttpGet]
	public async Task<IActionResult> Create()
	{
		await LoadListsAsync();
		PurchaseInvoiceCreateDto model = new PurchaseInvoiceCreateDto
		{
			InvoiceDate = DateTime.Today,
			ExchangeRate = null
		};
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(PurchaseInvoiceCreateDto model)
	{
		if (!ModelState.IsValid)
		{
			await LoadListsAsync();
			return View(model);
		}
		try
		{
			Guid id = await _service.CreateDraftAsync(model);
			TempData["Success"] = "Purchase invoice created successfully.";
			return RedirectToAction("Details", new { id });
		}
		catch (Exception ex)
		{
			await LoadListsAsync();
			TempData["Error"] = ex.Message;
			return View(model);
		}
	}

	[HttpGet]
	public async Task<IActionResult> Edit(Guid id)
	{
		var invoice = await _service.GetByIdAsync(id);
		if (invoice == null)
		{
			return NotFound();
		}
		if (invoice.Status != PurchaseInvoiceStatus.Draft)
		{
			TempData["Error"] = "Only draft invoices can be edited.";
			return RedirectToAction("Details", new { id });
		}
		PurchaseInvoiceUpdateDto updateDto = _mapper.Map<PurchaseInvoiceUpdateDto>(invoice);
		await LoadListsAsync();
		return View(updateDto);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(PurchaseInvoiceUpdateDto updateDto)
	{
		if (!ModelState.IsValid)
		{
			await LoadListsAsync();
			return View(updateDto);
		}
		try
		{
			await _service.UpdateDraftAsync(updateDto);
			TempData["Success"] = "Purchase invoice updated successfully.";
			return RedirectToAction("Details", new
			{
				id = updateDto.Id
			});
		}
		catch (Exception ex)
		{
			await LoadListsAsync();
			TempData["Error"] = ex.Message;
			return View(updateDto);
		}
	}

	[HttpGet]
	public async Task<IActionResult> Details(Guid id)
	{
		var invoice = await _service.GetByIdAsync(id);
		if (invoice == null)
		{
			return NotFound();
		}
		return View(invoice);
	}

	[HttpGet]
	public async Task<IActionResult> Print(Guid id)
	{
		var invoice = await _service.GetByIdAsync(id);
		if (invoice == null)
		{
			return NotFound();
		}
		return View(invoice);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Post(Guid id)
	{
		try
		{
			await _service.PostAsync(id);
			TempData["Success"] = "Purchase invoice posted. Use Receive goods (GRN) to add delivered quantities to stock.";
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Details", new { id });
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Cancel(Guid id)
	{
		try
		{
			await _service.CancelAsync(id);
			TempData["Success"] = "Purchase invoice cancelled successfully.";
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
		IEnumerable<CompanyDto> companies = await _companyService.GetAllAsync();
		IEnumerable<WarehouseDto> warehouses = await _warehouseService.GetWarehousesAsync();
		IEnumerable<SupplierDto> suppliers = await _supplierService.GetAllAsync();
		IEnumerable<CurrencyDto> currencies = await _currencyService.GetAllAsync();
		IEnumerable<ProductDto> products = await _productService.GetAllAsync();
		var shippers = await _shipperService.GetAllAsync();
		ViewBag.Shippers = new SelectList(shippers.Where(x => x.IsActive), "Id", "Name");
		ViewBag.Companies = new SelectList(companies, "Id", "NameEn");
		ViewBag.Warehouses = new SelectList(warehouses.Where((WarehouseDto x) => x.IsActive), "Id", "NameEn");
		ViewBag.Suppliers = new SelectList(suppliers.Where((SupplierDto x) => x.IsActive), "Id", "NameEn");
		ViewBag.Currencies = new SelectList(currencies.Where((CurrencyDto x) => x.IsActive), "Id", "Code");
		ViewBag.Products = (from x in products
			where x.IsActive
			select new { x.Id, x.Code, x.NameEn, x.NameAr }).ToList();
	}
}
