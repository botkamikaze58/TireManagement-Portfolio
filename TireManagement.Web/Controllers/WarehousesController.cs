using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Warehouses;

namespace TireManagement.Web.Controllers;

public class WarehousesController : Controller
{
	private readonly IWarehouseService _warehouseService;
	private readonly IMapper _mapper;

	public WarehousesController(IWarehouseService warehouseService, IMapper mapper)
	{
		_warehouseService = warehouseService;
		_mapper = mapper;
	}

	public async Task<IActionResult> Index()
	{
		IEnumerable<WarehouseDto> warehouses = await _warehouseService.GetWarehousesAsync();
		await LoadParentWarehousesAsync();
		return View(warehouses);
	}

	[HttpGet]
	public async Task<IActionResult> Create()
	{
		await LoadParentWarehousesAsync();
		return View(new CreateWarehouseDto());
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CreateWarehouseDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please provide valid warehouse details.";
			return RedirectToAction("Index");
		}
		try
		{
			await _warehouseService.CreateWarehouseAsync(model);
			TempData["Success"] = "CreateSuccess";
			return RedirectToAction("Index");
		}
		catch (InvalidOperationException ex)
		{
			TempData["Error"] = ex.Message;
			return RedirectToAction("Index");
		}
	}

	[HttpGet]
	public async Task<IActionResult> Edit(Guid id)
	{
		var warehouse = await _warehouseService.GetWarehouseByIdAsync(id);
		if (warehouse == null)
		{
			return NotFound();
		}
		var model = _mapper.Map<UpdateWarehouseDto>(warehouse);
		await LoadParentWarehousesAsync(model.ParentWarehouseId, id);
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(UpdateWarehouseDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please provide valid warehouse details.";
			return RedirectToAction("Index");
		}
		try
		{
			await _warehouseService.UpdateWarehouseAsync(model);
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
			await _warehouseService.DeleteWarehouseAsync(id);
			TempData["Success"] = "DeleteSuccess";
		}
		catch (InvalidOperationException ex)
		{
			InvalidOperationException ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Index");
	}

	private async Task LoadParentWarehousesAsync(Guid? selectedParentId = null, Guid? excludeWarehouseId = null)
	{
		bool isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");
		IEnumerable<WarehouseDto> warehouses = await _warehouseService.GetWarehousesAsync();
		ViewBag.ParentWarehouses = warehouses.Where((WarehouseDto warehouse) =>
		{
			int result;
			if (warehouse.IsMainWarehouse)
			{
				Guid id = warehouse.Id;
				Guid? guid = excludeWarehouseId;
				if (id != guid)
				{
					result = (warehouse.IsActive ? 1 : 0);
					goto IL_003a;
				}
			}
			result = 0;
			goto IL_003a;
			IL_003a:
			return (byte)result != 0;
		}).Select((WarehouseDto warehouse) =>
		{
			SelectListItem selectListItem = new SelectListItem
			{
				Value = warehouse.Id.ToString(),
				Text = (isArabic ? warehouse.NameAr : warehouse.NameEn)
			};
			Guid id = warehouse.Id;
			Guid? guid = selectedParentId;
			selectListItem.Selected = id == guid;
			return selectListItem;
		}).ToList();
	}
}
