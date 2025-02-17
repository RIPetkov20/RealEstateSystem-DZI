using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.Property.Contract;
using RealEstateSystem.Services.Property.Models;

namespace RealEstateSystem.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class PropertyController : Controller
    {
        private readonly IPropertyService propertyService;

        public PropertyController(IPropertyService propertyService)
        {
            this.propertyService = propertyService;
        }

        [HttpGet("/index")]
        public async Task<IActionResult> Index()
        {
            var properties = await this.propertyService.GetAllPropertiesAsync();
            var viewModels = new List<PropertyViewModel>();

            foreach (var property in properties)
            {
                viewModels.Add(new PropertyViewModel
                {
                    Id = property.Id,
                    Name = property.Name,
                    Address = property.Address,
                    Owner = property.Owner,
                    RentAmount = property.RentAmount,
                });
            }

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
            if (!this.ModelState.IsValid)
            {
                return this.View(viewModel);
            }

            var model = new Property
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Address = viewModel.Address,
                Owner = viewModel.Owner,
                RentAmount = viewModel.RentAmount,
            };

            await this.propertyService.AddPropertyAsync(model);
            return this.RedirectToAction("Index");
        }

        [HttpGet("/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await this.propertyService.GetPropertyByIdAsync(id);
            if (dto == null)
            {
                return this.NotFound();
            }

            var viewModel = new PropertyViewModel
                {
                    Id = dto.Id,
                    Name = dto.Name,
                    Address = dto.Address,
                    Owner = dto.Owner,
                    RentAmount = dto.RentAmount,
                };

            return this.View(viewModel);
        }

        [HttpPost("/edit")]
        public async Task<IActionResult> Edit(PropertyViewModel viewModel)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(viewModel);
            }

            var model = new Property
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Address = viewModel.Address,
                Owner = viewModel.Owner,
                RentAmount = viewModel.RentAmount,
            };

            await this.propertyService.UpdatePropertyAsync(model);
            return this.RedirectToAction("Index");
        }

        [HttpGet("/delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var dto = await this.propertyService.GetPropertyByIdAsync(id);
            if (dto == null)
            {
                return this.NotFound();
            }

            var viewModel = new PropertyViewModel
                {
                    Id = dto.Id,
                    Name = dto.Name,
                    Address = dto.Address,
                    Owner = dto.Owner,
                    RentAmount = dto.RentAmount,
                };

            return this.View(viewModel);
        }

        [HttpPost("/delete")]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            await this.propertyService.DeletePropertyAsync(id);
            return this.RedirectToAction("Index");
        }
    }