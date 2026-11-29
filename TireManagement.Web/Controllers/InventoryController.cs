using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Inventory;
using TireManagement.BLL.VModels.Products;
using TireManagement.BLL.VModels.Warehouses;

namespace TireManagement.Web.Controllers;

public class InventoryController : Controller
{
	private readonly IInventoryService _inventoryService;

	private readonly IWarehouseService _warehouseService;

	private readonly IProductService _productService;

	public InventoryController(IInventoryService inventoryService, IWarehouseService warehouseService, IProductService productService)
	{
		_inventoryService = inventoryService;
		_warehouseService = warehouseService;
		_productService = productService;
	}

	public async Task<IActionResult> Index(Guid? warehouseId, Guid? productId)
	{
		IEnumerable<StockInquiryDto> model = await _inventoryService.GetStockInquiryAsync(warehouseId, productId);
		await LoadLookupsAsync(warehouseId, productId);
		return View(model);
	}

	public async Task<IActionResult> Card(Guid warehouseId, Guid productId)
	{
		IEnumerable<StockCardDto> model = await _inventoryService.GetStockCardAsync(warehouseId, productId);
        var warehouse = (await _warehouseService.GetWarehousesAsync()).FirstOrDefault(x => x.Id == warehouseId);
        var product = await _productService.GetByIdAsync(productId);
        if (warehouse is null || product is null) return NotFound();
        ViewBag.WarehouseName = warehouse.NameEn;
        ViewBag.ProductName = product.Code + " — " + product.NameEn;
        ViewBag.Stock = await _inventoryService.GetStockInfoAsync(warehouseId, productId);
		ViewBag.WarehouseId = warehouseId;
		ViewBag.ProductId = productId;
		return View(model);
	}

	private async Task LoadLookupsAsync(Guid? warehouseId, Guid? productId)
	{
		bool isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");
		IEnumerable<WarehouseDto> warehouses = await _warehouseService.GetWarehousesAsync();
		IEnumerable<ProductDto> products = await _productService.GetAllAsync();
		ViewBag.Warehouses = new SelectList(from x in warehouses
			where x.IsActive
			select new
			{
				Id = x.Id,
				Name = (isArabic ? x.NameAr : x.NameEn)
			}, "Id", "Name", warehouseId);
		ViewBag.Products = new SelectList(from x in products
			where x.IsActive
			select new
			{
				Id = x.Id,
				Name = x.Code + " - " + (isArabic ? x.NameAr : x.NameEn)
			}, "Id", "Name", productId);
	}
}
