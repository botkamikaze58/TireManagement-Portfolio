using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Inventory;
using TireManagement.BLL.VModels.Products;
using TireManagement.BLL.VModels.Warehouses;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.Web.Controllers;

public class StockTransferController : Controller
{
	private readonly IInventoryService _inventoryService;
	private readonly IStockTransferService _service;

	private readonly IWarehouseService _warehouseService;

	private readonly IProductService _productService;

	public StockTransferController(IStockTransferService service, IWarehouseService warehouseService, IProductService productService, IInventoryService inventoryService)
	{
		_inventoryService = inventoryService;
		_service = service;
		_warehouseService = warehouseService;
		_productService = productService;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _service.GetAllAsync());
	}

	[HttpGet]
	public async Task<IActionResult> Create(Guid? fromWarehouseId)
	{
		await LoadLookupsAsync();
		CreateStockTransferDto model = new CreateStockTransferDto
		{
			FromWarehouseId = fromWarehouseId ?? Guid.Empty,
			TransferDate = DateTime.Today
		};
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CreateStockTransferDto model)
	{
		if (!ModelState.IsValid)
		{
			await LoadLookupsAsync();
			return View(model);
		}
		try
		{
			await _service.CreateAsync(model);
			TempData["Success"] = "Transfer created successfully.";
			return RedirectToAction("Index");
		}
		catch (Exception ex)
		{
			ModelState.AddModelError(string.Empty, ex.Message);
			await LoadLookupsAsync();
			return View(model);
		}
	}

	public async Task<IActionResult> Details(Guid id)
	{
		var transfer = await _service.GetByIdAsync(id);
		if (transfer == null)
		{
			return NotFound();
		}
		return View(transfer);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Post(Guid id)
	{
		try
		{
			await _service.PostAsync(id);
			TempData["Success"] = "Transfer posted successfully.";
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
			TempData["Success"] = "Transfer cancelled successfully.";
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Details", new { id });
	}

    [HttpGet]
    public async Task<IActionResult> Availability(Guid warehouseId, Guid productId)
    {
        var stock = await _inventoryService.GetStockInfoAsync(warehouseId, productId);
        return Json(new { available = stock.AvailableQuantity });
    }

	private async Task LoadLookupsAsync()
	{
		IEnumerable<WarehouseDto> warehouses = await _warehouseService.GetWarehousesAsync();
		IEnumerable<ProductDto> products = await _productService.GetAllAsync();
		ViewBag.Warehouses = new SelectList(warehouses.Where((WarehouseDto x) => x.IsActive), "Id", "NameEn");
		ViewBag.Products = (from x in products
			where x.IsActive
			select new
			{
				Id = x.Id,
				Name = x.Code + " - " + x.NameEn
			}).ToList();
	}
}

