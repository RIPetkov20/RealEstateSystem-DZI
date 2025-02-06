/*using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.Property.Contract;

namespace RealEstateSystem.Presentation.Controllers;

public class AdminController : Controller
{
    private readonly IPropertyService propertyService;

    public AdminController(IPropertyService propertyService)
    {
        this.propertyService = propertyService;
    }

    public async Task<IActionResult> Dashboard()
    {
        var properties = await this.propertyService.GetAllPropertiesAsync();
        return View(properties);
    }

    public async Task<IActionResult> Details(int id)
    {
        var property = await this.propertyService.GetPropertyByIdAsync(id);
        if (property == null) return NotFound();
        return View(property);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(PropertyViewModel model)
    {
        if (!this.ModelState.IsValid) return View(model);
        await this.propertyService.AddPropertyAsync(model);
        return this.RedirectToAction("Dashboard");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var property = await this.propertyService.GetPropertyByIdAsync(id);
        if (property == null) return NotFound();
        return View(property);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(PropertyViewModel model)
    {
        if (!this.ModelState.IsValid) return View(model);
        await this.propertyService.UpdatePropertyAsync(model);
        return RedirectToAction("Dashboard");
    }

    public async Task<IActionResult> Delete(int id)
    {
        await this.propertyService.DeletePropertyAsync(id);
        return RedirectToAction("Dashboard");
    }
}*/