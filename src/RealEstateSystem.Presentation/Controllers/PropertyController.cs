using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly int pageSize = 10;

        public PropertyController(IPropertyService propertyService)
        {
            this.propertyService = propertyService;
        }

        [HttpGet("/index")]
        public async Task<IActionResult> Index(int page = 1)
        {
            // Fetch all properties from the service
            var properties = await this.propertyService.GetAllPropertiesAsync();

            // Convert to a list for counting and pagination
            var propertyList = properties.ToList();

            // Calculate pagination details
            var totalItems = propertyList.Count;
            var pagedProperties = propertyList
                .Skip((page - 1) * this.pageSize)
                .Take(this.pageSize)
                .ToList();

            // Map to ViewModel
            var viewModels = pagedProperties.Select(property => new PropertyViewModel
            {
                Id = property.Id,
                Name = property.Name,
                Description = property.Description,
                AreaId = property.AreaId,
                AreaName = property.AreaName,
                PropertyTypeId = property.PropertyTypeId,
                PropertyTypeName = property.PropertyTypeName,
                Location = property.Location,
                Owner = property.Owner,
                Price = property.Price,
                IsForRent = property.IsForRent,
                IsForSale = property.IsForSale,
            }).ToList();

            // Create the ViewModel with pagination info
            var model = new PropertyListViewModel
            {
                Properties = viewModels,
                PagingInfo = new PagingInfo
                {
                    CurrentPage = page,
                    ItemsPerPage = this.pageSize,
                    TotalItems = totalItems,
                },
            };

            return this.View(model);
        }

        /*[HttpGet("/index")]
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
                    Description = property.Description,
                    Type = property.Type,
                    Location = property.Location,
                    Owner = property.Owner,
                    Price = property.Price,
                    IsForRent = property.IsForRent,
                    IsForSale = property.IsForSale,
                });
            }

            return this.View(viewModels);
        }*/

        [HttpGet("/create")]
        public async Task<IActionResult> Create()
        {
            var viewModel = new PropertyViewModel
            {
                AvailableAreas = await this.propertyService.GetPropertyAreasAsync(), // Fetch available areas
                AvailablePropertyTypes = await this.propertyService.GetPropertyTypesAsync(),
            };
            return this.View(viewModel);
        }

        [HttpPost("/create")]
        public async Task<IActionResult> Create(PropertyViewModel viewModel)
        {
            if (!this.ModelState.IsValid)
            {
                viewModel.AvailableAreas = await this.propertyService.GetPropertyAreasAsync(); // Reload types if validation fails
                viewModel.AvailablePropertyTypes = await this.propertyService.GetPropertyTypesAsync(); // Reload types if validation fails
                return this.View(viewModel);
            }

            var property = new Property
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                AreaId = viewModel.AreaId,
                Description = viewModel.Description,
                PropertyTypeId = viewModel.PropertyTypeId,
                Location = viewModel.Location,
                Owner = viewModel.Owner,
                Price = viewModel.Price!.Value,
                IsForRent = viewModel.IsForRent,
                IsForSale = viewModel.IsForSale,
            };

            await this.propertyService.AddPropertyAsync(property);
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
                    Description = dto.Description,
                    AreaId = dto.AreaId,
                    PropertyTypeId = dto.PropertyTypeId,
                    Location = dto.Location,
                    Owner = dto.Owner,
                    Price = dto.Price,
                    IsForRent = dto.IsForRent,
                    IsForSale = dto.IsForSale,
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

            Console.WriteLine($"Editing property with ID: {viewModel.Id}, Name: {viewModel.Name}");

            var model = new Property
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Description = viewModel.Description,
                AreaId = viewModel.AreaId,
                PropertyTypeId = viewModel.PropertyTypeId,
                Location = viewModel.Location,
                Owner = viewModel.Owner,
                Price = viewModel.Price!.Value,
                IsForRent = viewModel.IsForRent,
                IsForSale = viewModel.IsForSale,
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
                    Description = dto.Description,
                    PropertyTypeName = dto.PropertyTypeName,
                    Location = dto.Location,
                    Owner = dto.Owner,
                    Price = dto.Price!.Value,
                    IsForRent = dto.IsForRent,
                    IsForSale = dto.IsForSale,
                };

            return this.View(viewModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            return this.Ok(await this.propertyService.DeletePropertyAsync(id));
        }
    }