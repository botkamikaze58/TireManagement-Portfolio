using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Shippers;
namespace TireManagement.Web.Controllers;
public class ShippersController : Controller
{
    private readonly IShipperService _service;
    private readonly IMapper _mapper;

    public ShippersController(IShipperService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index() => View(await _service.GetAllAsync());

    [HttpGet]
    public async Task<IActionResult> Create() => await ShowFormAsync(new CreateShipperDto());

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var shipper = await _service.GetByIdAsync(id);
        if (shipper is null) return NotFound();
        var dto = _mapper.Map<UpdateShipperDto>(shipper);
        return await ShowFormAsync(dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateShipperDto dto)
    {
        if (!ModelState.IsValid) return await ShowFormAsync(dto);
        try
        {
            await _service.CreateAsync(dto);
            TempData["Success"] = "Shipper created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await ShowFormAsync(dto);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateShipperDto dto)
    {
        if (!ModelState.IsValid) return await ShowFormAsync(dto);
        try
        {
            await _service.UpdateAsync(dto);
            TempData["Success"] = "Shipper updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await ShowFormAsync(dto);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Shipper deleted successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ShowFormAsync(CreateShipperDto dto)
    {
        ViewBag.Form = dto;
        ViewBag.OpenForm = true;
        var shippers = await _service.GetAllAsync();
        return View("Index", shippers);
    }
}
