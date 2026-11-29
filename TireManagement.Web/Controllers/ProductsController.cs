using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Brands;
using TireManagement.BLL.VModels.Categories;
using TireManagement.BLL.VModels.Products;
using TireManagement.BLL.VModels.Units;

namespace TireManagement.Web.Controllers;

public class ProductsController : Controller
{
	private readonly IProductService _productService;

	private readonly ICategoryService _categoryService;

	private readonly IBrandService _brandService;

	private readonly IUnitService _unitService;

	public ProductsController(IProductService productService, ICategoryService categoryService, IBrandService brandService, IUnitService unitService)
	{
		_productService = productService;
		_categoryService = categoryService;
		_brandService = brandService;
		_unitService = unitService;
	}

	public async Task<IActionResult> Index()
	{
		IEnumerable<ProductDto> products = await _productService.GetAllAsync();
		await LoadLookupsAsync();
		return View(products);
	}

	public IActionResult Create()
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CreateProductDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _productService.CreateAsync(model);
			TempData["Success"] = "CreateSuccess";
			return RedirectToAction("Index");
		}
		catch (InvalidOperationException ex)
		{
			TempData["Error"] = ex.Message;
			return RedirectToAction("Index");
		}
	}

	public IActionResult Edit(Guid id)
	{
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(UpdateProductDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _productService.UpdateAsync(model);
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
			await _productService.DeleteAsync(id);
			TempData["Success"] = "DeleteSuccess";
		}
		catch (InvalidOperationException ex)
		{
			InvalidOperationException ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Index");
	}

	private async Task LoadLookupsAsync(Guid? categoryId = null, Guid? brandId = null, Guid? unitId = null)
	{
		bool isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");
		IEnumerable<CategoryDto> categories = await _categoryService.GetAllAsync();
		IEnumerable<BrandDto> brands = await _brandService.GetAllAsync();
		IEnumerable<UnitDto> units = await _unitService.GetAllAsync();
		ViewBag.Categories = categories.Where((CategoryDto category) => category.IsActive).Select((CategoryDto category) =>
		{
			SelectListItem selectListItem = new SelectListItem
			{
				Value = category.Id.ToString(),
				Text = (isArabic ? category.NameAr : category.NameEn)
			};
			Guid id = category.Id;
			Guid? guid = categoryId;
			selectListItem.Selected = id == guid;
			return selectListItem;
		}).ToList();
		ViewBag.Brands = brands.Where((BrandDto brand) => brand.IsActive).Select((BrandDto brand) =>
		{
			SelectListItem selectListItem = new SelectListItem
			{
				Value = brand.Id.ToString(),
				Text = (isArabic ? brand.NameAr : brand.NameEn)
			};
			Guid id = brand.Id;
			Guid? guid = brandId;
			selectListItem.Selected = id == guid;
			return selectListItem;
		}).ToList();
		ViewBag.Units = units.Where((UnitDto unit) => unit.IsActive).Select((UnitDto unit) =>
		{
			SelectListItem selectListItem = new SelectListItem
			{
				Value = unit.Id.ToString(),
				Text = (isArabic ? unit.NameAr : unit.NameEn)
			};
			Guid id = unit.Id;
			Guid? guid = unitId;
			selectListItem.Selected = id == guid;
			return selectListItem;
		}).ToList();
	}
}
