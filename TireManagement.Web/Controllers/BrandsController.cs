using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Brands;

namespace TireManagement.Web.Controllers;

public class BrandsController : Controller
{
	private readonly IBrandService _service;

	private readonly IMapper _mapper;

	public BrandsController(IBrandService service, IMapper mapper)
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
		return RedirectToAction("Index");
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(CreateBrandDto model)
	{
		if (!ModelState.IsValid)
		{
			TempData["Error"] = ModelState.Values.SelectMany((ModelStateEntry x) => x.Errors).FirstOrDefault()?.ErrorMessage ?? "Please check the entered data.";
			return RedirectToAction("Index");
		}
		try
		{
			await _service.CreateAsync(model);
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
		var brand = await _service.GetByIdAsync(id);
		if (brand == null)
		{
			return NotFound();
		}
		UpdateBrandDto model = _mapper.Map<UpdateBrandDto>(brand);
		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(UpdateBrandDto model)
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
