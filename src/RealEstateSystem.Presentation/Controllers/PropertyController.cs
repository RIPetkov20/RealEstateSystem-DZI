using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RealEstateSystem.Presentation.Models;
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

    public async Task<IActionResult> Index()
    {
        var propertiesDto = await this.propertyService.GetAllPropertiesAsync();
        var viewModel = this.mapper.Map<IEnumerable<PropertyViewModel>>(propertiesDto);
        return this.View(viewModel);
    }
}