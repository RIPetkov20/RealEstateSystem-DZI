using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.DTOs;
using RealEstateSystem.Services.Property.Contract;

namespace RealEstateSystem.Presentation.Controllers;

public class PropertyController : Controller
{
    private readonly IPropertyService propertyService;
    private readonly IMapper mapper;

    public PropertyController(IPropertyService propertyService, IMapper mapper)
    {
        this.propertyService = propertyService;
        this.mapper = mapper;
    }

    [HttpGet("/index")]
    public IActionResult Index()
    {
        var properties = this.propertyService.GetAllProperties();
        var viewModels = this.mapper.Map<IEnumerable<PropertyViewModel>>(properties);
        return this.View(viewModels);
    }

    [HttpGet("/create")]
    public IActionResult Create()
    {
        return this.View();
    }

    [HttpPost("/create")]
    public async Task<IActionResult> Create(PropertyViewModel viewModel)
    {
        if (this.ModelState.IsValid)
        {
            var dto = this.mapper.Map<PropertyDTO>(viewModel);
            this.propertyService.AddProperty(dto);
            return this.RedirectToAction("Index");
        }

        return this.View(viewModel);
    }

    [HttpGet("/edit")]
    public IActionResult Edit(int id)
    {
        var dto = this.propertyService.GetPropertyById(id);
        var viewModel = this.mapper.Map<PropertyViewModel>(dto);
        return this.View(viewModel);
    }

    [HttpPost("/edit")]
    public async Task<IActionResult> Edit(PropertyViewModel viewModel)
    {
        if (this.ModelState.IsValid)
        {
            var dto = this.mapper.Map<PropertyDTO>(viewModel);
            this.propertyService.UpdateProperty(dto);
            return this.RedirectToAction("Index");
        }

        return this.View(viewModel);
    }

    [HttpGet("/delete")]
    public IActionResult Delete(int id)
    {
        var dto = this.propertyService.GetPropertyById(id);
        var viewModel = this.mapper.Map<PropertyViewModel>(dto);
        return this.View(viewModel);
    }

    [HttpPost("/delete")]
    public async Task<IActionResult> ConfirmDelete(int id)
    {
        this.propertyService.DeleteProperty(id);
        return this.RedirectToAction("Index");
    }
}