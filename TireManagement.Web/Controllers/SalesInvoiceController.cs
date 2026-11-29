using AutoMapper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Company;
using TireManagement.BLL.VModels.Currency;
using TireManagement.BLL.VModels.Customers;
using TireManagement.BLL.VModels.Inventory;
using TireManagement.BLL.VModels.Products;
using TireManagement.BLL.VModels.Sales;
using TireManagement.BLL.VModels.Warehouses;

namespace TireManagement.Web.Controllers;

public class SalesInvoiceController : Controller
{
	private readonly ISalesInvoiceService _salesInvoiceService;

    private readonly IMapper _mapper;

	private readonly ICompanyService _companyService;

	private readonly IWarehouseService _warehouseService;

	private readonly ICustomerService _customerService;

	private readonly ICurrencyService _currencyService;

	private readonly IProductService _productService;

	private readonly IInventoryService _inventoryService;

	private readonly IPurchaseInvoiceService _purchaseInvoiceService;

	public SalesInvoiceController(IMapper mapper, ISalesInvoiceService salesInvoiceService, ICompanyService companyService, IWarehouseService warehouseService, ICustomerService customerService, ICurrencyService currencyService, IProductService productService, IInventoryService inventoryService, IPurchaseInvoiceService purchaseInvoiceService)
	{
		_salesInvoiceService = salesInvoiceService;
        _mapper = mapper;
		_companyService = companyService;
		_warehouseService = warehouseService;
		_customerService = customerService;
		_currencyService = currencyService;
		_productService = productService;
		_inventoryService = inventoryService;
		_purchaseInvoiceService = purchaseInvoiceService;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _salesInvoiceService.GetAllAsync());
	}

	public async Task<IActionResult> Create()
	{
		await LoadListsAsync();
		SalesInvoiceCreateDto model = new SalesInvoiceCreateDto
		{
			InvoiceDate = DateTime.Today,
			ExchangeRate = 1m,
			PaymentMethod = PaymentMethod.Cash
		};
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(SalesInvoiceCreateDto model)
	{
		if (!ModelState.IsValid)
		{
			await LoadListsAsync();
			return View(model);
		}
		try
		{
			Guid id = await _salesInvoiceService.CreateAsync(model);
			TempData["Success"] = "CreateSuccess";
			return RedirectToAction("Details", new { id });
		}
		catch (Exception ex)
		{
			ModelState.AddModelError(string.Empty, ex.Message);
			await LoadListsAsync();
			return View(model);
		}
	}

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var invoice = await _salesInvoiceService.GetByIdAsync(id);
        if (invoice == null)
            return NotFound();

        if (invoice.Status != SalesInvoiceStatus.Draft)
        {
            TempData["Error"] = "Only draft invoices can be edited.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var model = _mapper.Map<SalesInvoiceUpdateDto>(invoice);
        await LoadListsAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SalesInvoiceUpdateDto model)
    {
        if (!ModelState.IsValid)
        {
            await LoadListsAsync();
            return View(model);
        }

        try
        {
            await _salesInvoiceService.UpdateAsync(model);
            TempData["Success"] = "Sales invoice updated successfully.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadListsAsync();
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _salesInvoiceService.DeleteAsync(id);
            TempData["Success"] = "Sales invoice deleted successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

	public async Task<IActionResult> Details(Guid id)
	{
		var invoice = await _salesInvoiceService.GetByIdAsync(id);
		if (invoice == null)
		{
			return NotFound();
		}
		return View(invoice);
	}

	public async Task<IActionResult> Print(Guid id)
	{
		var invoice = await _salesInvoiceService.GetByIdAsync(id);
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
			await _salesInvoiceService.PostAsync(id);
			TempData["Success"] = "InvoicePostedSuccess";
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
			await _salesInvoiceService.CancelAsync(id);
			TempData["Success"] = "InvoiceCancelledSuccess";
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Details", new { id });
	}

	[HttpGet]
	public async Task<IActionResult> GetProductStock(Guid warehouseId, Guid productId)
	{
		try
		{
			var product = await _productService.GetByIdAsync(productId);
			if (product == null)
			{
				return Json(new
				{
					success = false,
					message = "Product not found"
				});
			}
			StockInfoDto stock = await _inventoryService.GetStockInfoAsync(warehouseId, productId);
			var costs = stock.AverageCost > 0m
				? new Dictionary<Guid, decimal>()
				: await _purchaseInvoiceService.GetLatestPurchaseCostsAsync(new[] { productId });
			return Json(new
			{
				success = true,
				productId = product.Id,
				code = product.Code,
				barcode = (string?)null,
				nameAr = product.NameAr,
				nameEn = product.NameEn,
				currentCost = ((stock.AverageCost > 0m) ? stock.AverageCost : costs.GetValueOrDefault(productId)),
				taxRate = 17m,
				availableStock = stock.AvailableQuantity
			});
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			return Json(new
			{
				success = false,
				message = ex2.Message
			});
		}
	}

	private async Task LoadListsAsync()
	{
		bool isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");
		IEnumerable<CompanyDto> companies = await _companyService.GetAllAsync();
		IEnumerable<WarehouseDto> warehouses = await _warehouseService.GetWarehousesAsync();
		IEnumerable<CustomerDto> customers = await _customerService.GetAllAsync();
		IEnumerable<CurrencyDto> currencies = await _currencyService.GetAllAsync();
		IEnumerable<ProductDto> products = await _productService.GetAllAsync();
		Dictionary<Guid, decimal> purchaseCosts = await _purchaseInvoiceService.GetLatestPurchaseCostsAsync(products.Select((ProductDto x) => x.Id));
		ViewBag.Companies = new SelectList(companies, "Id", isArabic ? "NameAr" : "NameEn");
		ViewBag.Warehouses = new SelectList(from x in warehouses
			where x.IsActive
			select new
			{
				Id = x.Id,
				Name = (isArabic ? x.NameAr : x.NameEn) + ((x.ParentWarehouseName == null) ? " (Main)" : (" (" + x.ParentWarehouseName + ")"))
			}, "Id", "Name");
		ViewBag.Customers = new SelectList(from x in customers
			where x.IsActive
			select new
			{
				Id = x.Id,
				Name = x.NameEn + (string.IsNullOrEmpty(x.Phone) ? "" : (" (" + x.Phone + ")"))
			}, "Id", "Name");
		ViewBag.Currencies = new SelectList(currencies.Where((CurrencyDto x) => x.IsActive), "Id", "Code");
		ViewBag.PaymentMethods = new SelectList(Enum.GetValues<PaymentMethod>());
		ViewBag.ProductsList = (from x in products
			where x.IsActive
			select new
			{
				Id = x.Id,
				Code = x.Code,
				Barcode = (string?)null,
				Name = (isArabic ? x.NameAr : x.NameEn),
				CurrentCost = purchaseCosts.GetValueOrDefault(x.Id)
			}).ToList();
	}
}
