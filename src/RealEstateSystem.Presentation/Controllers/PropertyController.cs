using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.Property.Contract;
using Property = RealEstateSystem.Services.Property.Models.Property;

namespace RealEstateSystem.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class PropertyController : Controller
    {
        private readonly IPropertyService propertyService;
        private readonly int pageSize = 10;

        public PropertyController(RealEstateDbContext context, IPropertyService propertyService)
        {
            this.propertyService = propertyService;
        }

        [HttpGet("/index")]
        public async Task<IActionResult> Index(int? areaId, int? propertyTypeId, int page = 1)
        {
            // Fetch all properties from the service
            var properties = await this.propertyService.GetAllPropertiesAsync();

            // Apply filters if they are provided
            if (areaId.HasValue)
            {
                properties = properties.Where(p => p.AreaId == areaId).ToList();
            }

            if (propertyTypeId.HasValue)
            {
                properties = properties.Where(p => p.PropertyTypeId == propertyTypeId).ToList();
            }

            // Convert to a list for counting and pagination
            var propertyList = properties.ToList();
            var totalItems = propertyList.Count;

            var pagedProperties = properties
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
                AreaName = property.AreaName, // Ensure property.Area is loaded
                PropertyTypeId = property.PropertyTypeId,
                PropertyTypeName = property.PropertyTypeName, // Ensure property.PropertyType is loaded
                Location = property.Location,
                Owner = property.Owner,
                Price = property.Price,
                IsForRent = property.IsForRent,
                IsForSale = property.IsForSale,
                ImagePath = property.ImagePath,
            }).ToList();

            var areas = await this.propertyService.GetPropertyAreasAsync();
            var propertyTypes = await this.propertyService.GetPropertyTypesAsync();

            // Create the ViewModel with pagination & filters
            var model = new PropertyListViewModel
            {
                Properties = viewModels,
                AvailableAreas = areas,
                AvailablePropertyTypes = propertyTypes,
                SelectedAreaId = areaId,
                SelectedPropertyTypeId = propertyTypeId,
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
                AvailableConstructionTypes = await this.propertyService.GetConstructionTypesAsync(),
                AvailableDegreesOfCompletion = await this.propertyService.GetDegreesOfCompletionAsync(),
                AvailableFloors = await this.propertyService.GetFloorsAsync(),
            };
            return this.View(viewModel);
        }

        [HttpPost("/create")]
        public async Task<IActionResult> Create(PropertyViewModel viewModel)
        {
            if (!this.ModelState.IsValid)
            {
                viewModel.AvailableAreas = await this.propertyService.GetPropertyAreasAsync();
                viewModel.AvailablePropertyTypes = await this.propertyService.GetPropertyTypesAsync();
                viewModel.AvailableConstructionTypes = await this.propertyService.GetConstructionTypesAsync();
                viewModel.AvailableDegreesOfCompletion = await this.propertyService.GetDegreesOfCompletionAsync();
                viewModel.AvailableFloors = await this.propertyService.GetFloorsAsync();
                return this.View(viewModel);
            }

            // Handle single image upload
            if (viewModel.ImageFile != null && viewModel.ImageFile.Length > 0)
            {
                var imagePath = await this.SaveImageAsync(viewModel.ImageFile);
                viewModel.ImagePath = imagePath;
            }

            var property = new Property
            {
                Name = viewModel.Name,
                Space = viewModel.Space,
                ConstructionTypeId = viewModel.ConstructionTypeId,
                YearOfConstruction = viewModel.YearOfConstruction,
                DegreeOfCompletionId = viewModel.DegreeOfCompletionId,
                FloorId = viewModel.FloorId,
                FloorNumber = viewModel.FloorNumber,
                Yard = viewModel.Yard,
                Description = viewModel.Description,
                PropertyTypeId = viewModel.PropertyTypeId,
                AreaId = viewModel.AreaId,
                Location = viewModel.Location,
                LocationLat = viewModel.LocationLat,
                LocationLng = viewModel.LocationLng,
                Owner = viewModel.Owner,
                Price = viewModel.Price!.Value,
                IsForRent = viewModel.IsForRent,
                IsForSale = viewModel.IsForSale,
                Furnished = viewModel.Furnished,
                Unfurnished = viewModel.Unfurnished,
                SeaPanorama = viewModel.SeaPanorama,
                MountainPanorama = viewModel.MountainPanorama,
                GarageOrParkingSpace = viewModel.GarageOrParkingSpace,
                AfterRepair = viewModel.AfterRepair,
                ForRepair = viewModel.ForRepair,
                InAClosedComplex = viewModel.InAClosedComplex,
                Gasified = viewModel.Gasified,
                ImagePath = viewModel.ImagePath, // Save single image path
            };

            await this.propertyService.AddPropertyAsync(property);
            return this.RedirectToAction("Index");
        }

        /*[HttpPost("/create")]
        public async Task<IActionResult> Create(PropertyViewModel viewModel)
        {
            if (!this.ModelState.IsValid)
            {
                /*viewModel.AvailableAreas = await this.propertyService.GetPropertyAreasAsync();#1# // Reload types if validation fails
                viewModel.AvailablePropertyTypes = await this.propertyService.GetPropertyTypesAsync(); // Reload types if validation fails
                viewModel.AvailableConstructionTypes = await this.propertyService.GetConstructionTypesAsync();
                viewModel.AvailableDegreesOfCompletion = await this.propertyService.GetDegreesOfCompletionAsync();
                viewModel.AvailableFloors = await this.propertyService.GetFloorsAsync();
                return this.View(viewModel);
            }

            var property = new Property
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Space = viewModel.Space,
                ConstructionTypeId = viewModel.ConstructionTypeId,
                YearOfConstruction = viewModel.YearOfConstruction,
                DegreeOfCompletionId = viewModel.DegreeOfCompletionId,
                FloorId = viewModel.FloorId,
                FloorNumber = viewModel.FloorNumber,
                Yard = viewModel.Yard,
                /*AreaId = viewModel.AreaId,#1#
                Description = viewModel.Description,
                PropertyTypeId = viewModel.PropertyTypeId,
                Location = viewModel.Location,
                Owner = viewModel.Owner,
                Price = viewModel.Price!.Value,
                IsForRent = viewModel.IsForRent,
                IsForSale = viewModel.IsForSale,
                Furnished = viewModel.Furnished,
                Unfurnished = viewModel.Unfurnished,
                SeaPanorama = viewModel.SeaPanorama,
                MountainPanorama = viewModel.MountainPanorama,
                GarageOrParkingSpace = viewModel.GarageOrParkingSpace,
                AfterRepair = viewModel.AfterRepair,
                ForRepair = viewModel.ForRepair,
                InAClosedComplex = viewModel.InAClosedComplex,
                Gasified = viewModel.Gasified,
            };

            await this.propertyService.AddPropertyAsync(property);
            return this.RedirectToAction("Index");
        }*/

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
                    AvailableAreas = await this.propertyService.GetPropertyAreasAsync(), // Fetch available areas
                    AvailablePropertyTypes = await this.propertyService.GetPropertyTypesAsync(),
                    AvailableConstructionTypes = await this.propertyService.GetConstructionTypesAsync(),
                    AvailableDegreesOfCompletion = await this.propertyService.GetDegreesOfCompletionAsync(),
                    AvailableFloors = await this.propertyService.GetFloorsAsync(),
                    Id = dto.Id,
                    Name = dto.Name,
                    Space = dto.Space,
                    ConstructionTypeId = dto.ConstructionTypeId,
                    YearOfConstruction = dto.YearOfConstruction,
                    DegreeOfCompletionId = dto.DegreeOfCompletionId,
                    FloorId = dto.FloorId,
                    FloorNumber = dto.FloorNumber,
                    Yard = dto.Yard,
                    AreaId = dto.AreaId,
                    Description = dto.Description,
                    PropertyTypeId = dto.PropertyTypeId,
                    Location = dto.Location,
                    LocationLat = dto.LocationLat,
                    LocationLng = dto.LocationLng,
                    Owner = dto.Owner,
                    Price = dto.Price,
                    IsForRent = dto.IsForRent,
                    IsForSale = dto.IsForSale,
                    Furnished = dto.Furnished,
                    Unfurnished = dto.Unfurnished,
                    SeaPanorama = dto.SeaPanorama,
                    MountainPanorama = dto.MountainPanorama,
                    GarageOrParkingSpace = dto.GarageOrParkingSpace,
                    AfterRepair = dto.AfterRepair,
                    ForRepair = dto.ForRepair,
                    InAClosedComplex = dto.InAClosedComplex,
                    Gasified = dto.Gasified,
                    ImagePath = dto.ImagePath,
                };

            return this.View(viewModel);
        }

        [HttpPost("/edit")]
        public async Task<IActionResult> Edit(PropertyViewModel viewModel)
        {
            if (!this.ModelState.IsValid)
            {
                viewModel.AvailableAreas = await this.propertyService.GetPropertyAreasAsync();
                viewModel.AvailablePropertyTypes = await this.propertyService.GetPropertyTypesAsync();
                viewModel.AvailableConstructionTypes = await this.propertyService.GetConstructionTypesAsync();
                viewModel.AvailableDegreesOfCompletion = await this.propertyService.GetDegreesOfCompletionAsync();
                viewModel.AvailableFloors = await this.propertyService.GetFloorsAsync();
                return this.View(viewModel);
            }

            Console.WriteLine($"Editing property with ID: {viewModel.Id}, Name: {viewModel.Name}");

            var existingProperty = await this.propertyService.GetPropertyByIdAsync(viewModel.Id);
            if (existingProperty == null)
            {
                return this.NotFound();
            }

            // Check if a new image file is uploaded
            if (viewModel.ImageFile != null && viewModel.ImageFile.Length > 0)
            {
                var imagePath = await this.SaveImageAsync(viewModel.ImageFile);
                viewModel.ImagePath = imagePath; // Use the new image
            }
            else
            {
                viewModel.ImagePath = existingProperty.ImagePath; // Keep the old image
            }

            var model = new Property
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Space = viewModel.Space,
                ConstructionTypeId = viewModel.ConstructionTypeId,
                YearOfConstruction = viewModel.YearOfConstruction,
                DegreeOfCompletionId = viewModel.DegreeOfCompletionId,
                FloorId = viewModel.FloorId,
                FloorNumber = viewModel.FloorNumber,
                Yard = viewModel.Yard,
                AreaId = viewModel.AreaId,
                Description = viewModel.Description,
                PropertyTypeId = viewModel.PropertyTypeId,
                Location = viewModel.Location,
                LocationLat = viewModel.LocationLat,
                LocationLng = viewModel.LocationLng,
                Owner = viewModel.Owner,
                Price = viewModel.Price!.Value,
                IsForRent = viewModel.IsForRent,
                IsForSale = viewModel.IsForSale,
                Furnished = viewModel.Furnished,
                Unfurnished = viewModel.Unfurnished,
                SeaPanorama = viewModel.SeaPanorama,
                MountainPanorama = viewModel.MountainPanorama,
                GarageOrParkingSpace = viewModel.GarageOrParkingSpace,
                AfterRepair = viewModel.AfterRepair,
                ForRepair = viewModel.ForRepair,
                InAClosedComplex = viewModel.InAClosedComplex,
                Gasified = viewModel.Gasified,
                ImagePath = viewModel.ImagePath,
            };

            await this.propertyService.UpdatePropertyAsync(model);
            return this.RedirectToAction("Index");
        }

        [HttpGet("/details")]
        public async Task<IActionResult> Details(int id)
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
                Space = dto.Space,
                ConstructionTypeId = dto.ConstructionTypeId,
                ConstructionTypeName = dto.ConstructionTypeName,
                YearOfConstruction = dto.YearOfConstruction,
                DegreeOfCompletionId = dto.DegreeOfCompletionId,
                DegreeOfCompletionName = dto.DegreeOfCompletionName,
                FloorId = dto.FloorId,
                FloorName = dto.FloorName,
                FloorNumber = dto.FloorNumber,
                Yard = dto.Yard,
                Description = dto.Description,
                PropertyTypeId = dto.PropertyTypeId,
                PropertyTypeName = dto.PropertyTypeName,
                Location = dto.Location,
                LocationLat = dto.LocationLat,
                LocationLng = dto.LocationLng,
                Owner = dto.Owner,
                Price = dto.Price,
                IsForRent = dto.IsForRent,
                IsForSale = dto.IsForSale,
                Furnished = dto.Furnished,
                Unfurnished = dto.Unfurnished,
                SeaPanorama = dto.SeaPanorama,
                MountainPanorama = dto.MountainPanorama,
                GarageOrParkingSpace = dto.GarageOrParkingSpace,
                AfterRepair = dto.AfterRepair,
                ForRepair = dto.ForRepair,
                InAClosedComplex = dto.InAClosedComplex,
                Gasified = dto.Gasified,
                ImagePath = dto.ImagePath,
            };

            return this.View(viewModel);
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
                    Space = dto.Space,
                    ConstructionTypeId = dto.ConstructionTypeId,
                    ConstructionTypeName = dto.ConstructionTypeName,
                    YearOfConstruction = dto.YearOfConstruction,
                    DegreeOfCompletionId = dto.DegreeOfCompletionId,
                    FloorId = dto.FloorId,
                    FloorName = dto.FloorName,
                    FloorNumber = dto.FloorNumber,
                    Yard = dto.Yard,
                    Description = dto.Description,
                    PropertyTypeId = dto.PropertyTypeId,
                    PropertyTypeName = dto.PropertyTypeName,
                    Location = dto.Location,
                    LocationLat = dto.LocationLat,
                    LocationLng = dto.LocationLng,
                    Owner = dto.Owner,
                    Price = dto.Price!.Value,
                    IsForRent = dto.IsForRent,
                    IsForSale = dto.IsForSale,
                    Furnished = dto.Furnished,
                    Unfurnished = dto.Unfurnished,
                    SeaPanorama = dto.SeaPanorama,
                    MountainPanorama = dto.MountainPanorama,
                    GarageOrParkingSpace = dto.GarageOrParkingSpace,
                    AfterRepair = dto.AfterRepair,
                    ForRepair = dto.ForRepair,
                    InAClosedComplex = dto.InAClosedComplex,
                    Gasified = dto.Gasified,
                };

            return this.View(viewModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            return this.Ok(await this.propertyService.DeletePropertyAsync(id));
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "properties");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            /*return Path.Combine("images", "properties", uniqueFileName);*/
            return Path.Combine(uniqueFileName);
        }
    }