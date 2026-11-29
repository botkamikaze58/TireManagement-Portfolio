using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Categories;

namespace TireManagement.Web.Controllers;

public class CategoriesController : Controller
{
	private readonly ICategoryService _service;

	private readonly IMapper _mapper;

	public CategoriesController(ICategoryService service, IMapper mapper)
	{
		_service = service;
		_mapper = mapper;
	}

	public async Task<IActionResult> Index()
	{
		return View(await _service.GetAllAsync());
	}

	public IActionResult Create()
	{
		return View(new CreateCategoryDto());
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CreateCategoryDto model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}
		try
		{
			await _service.CreateAsync(model);
			TempData["Success"] = "CreateSuccess";
			return RedirectToAction("Index");
		}
		catch (InvalidOperationException ex)
		{
			ModelState.AddModelError(string.Empty, ex.Message);
			return View(model);
		}
	}

	public async Task<IActionResult> Edit(Guid id)
	{
		var category = await _service.GetByIdAsync(id);
		if (category == null)
		{
			return NotFound();
		}
		UpdateCategoryDto model = _mapper.Map<UpdateCategoryDto>(category);
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(UpdateCategoryDto model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}
		try
		{
			await _service.UpdateAsync(model);
			TempData["Success"] = "UpdateSuccess";
			return RedirectToAction("Index");
		}
		catch (InvalidOperationException ex)
		{
			ModelState.AddModelError(string.Empty, ex.Message);
			return View(model);
		}
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(Guid id)
	{
		try
		{
			await _service.DeleteAsync(id);
			TempData["Success"] = "DeleteSuccess";
		}
		catch (InvalidOperationException ex)
		{
			InvalidOperationException ex2 = ex;
			TempData["Error"] = ex2.Message;
		}
		return RedirectToAction("Index");
	}
}
