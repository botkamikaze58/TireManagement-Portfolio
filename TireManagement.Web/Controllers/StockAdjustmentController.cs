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

public class StockAdjustmentController : Controller
{
	private readonly IStockAdjustmentService _service;

	private readonly IWarehouseService _warehouseService;

	private readonly IProductService _productService;

	private readonly IInventoryService _inventoryService;

	public StockAdjustmentController(IStockAdjustmentService service, IWarehouseService warehouseService, IProductService productService, IInventoryService inventoryService)
	{
		_service = service;
		_warehouseService = warehouseService;
		_productService = productService;
		_inventoryService = inventoryService;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _service.GetAllAsync());
	}

	[HttpGet]
	public async Task<IActionResult> Create()
	{
		await LoadLookupsAsync();
		StockAdjustmentDto model = new StockAdjustmentDto
		{
			AdjustmentDate = DateTime.Now
		};
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(StockAdjustmentDto model)
	{
		if (model.WarehouseId == Guid.Empty)
		{
			ModelState.AddModelError("WarehouseId", "Warehouse is required.");
		}
		if (!ModelState.IsValid)
		{
			await LoadLookupsAsync();
			return View(model);
		}
		try
		{
			await _service.CreateAsync(model);
			TempData["SuccessMessage"] = "Adjustment created successfully.";
			return RedirectToAction("Index");
		}
		catch (Exception ex)
		{
			ModelState.AddModelError(string.Empty, ex.Message);
			await LoadLookupsAsync();
			return View(model);
		}
	}

	[HttpGet]
	public async Task<IActionResult> GetStock(Guid warehouseId, Guid productId)
	{
		StockInfoDto stock = await _inventoryService.GetStockInfoAsync(warehouseId, productId);
		return Json(new
		{
			quantity = stock.Quantity,
			averageCost = stock.AverageCost
		});
	}

	public async Task<IActionResult> Details(Guid id)
	{
		var model = await _service.GetByIdAsync(id);
		if (model == null)
		{
			return NotFound();
		}
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Post(Guid id)
	{
		try
		{
			await _service.PostAsync(id);
			TempData["SuccessMessage"] = "Adjustment posted successfully.";
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["ErrorMessage"] = ex2.Message;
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
			TempData["SuccessMessage"] = "Adjustment cancelled successfully.";
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			TempData["ErrorMessage"] = ex2.Message;
		}
		return RedirectToAction("Details", new { id });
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

