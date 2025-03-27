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
                Images = new List<Services.Property.Models.PropertyImage>(),
            };

            if (viewModel.ImageFiles != null && viewModel.ImageFiles.Count > 0)
            {
                for (int i = 0; i < viewModel.ImageFiles.Count; i++)
                {
                    var imageFile = viewModel.ImageFiles[i];
                    if (imageFile.Length > 0)
                    {
                        var imagePath = await this.SaveImageAsync(imageFile);
                        property.Images.Add(new Services.Property.Models.PropertyImage
                        {
                            ImagePath = imagePath,
                            IsPrimary = i == 0, // First image is primary
                            DisplayOrder = i,
                        });
                    }
                }
            }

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
            var property = await this.propertyService.GetPropertyByIdAsync(id);
            if (property == null)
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
                    Id = property.Id,
                    Name = property.Name,
                    Space = property.Space,
                    ConstructionTypeId = property.ConstructionTypeId,
                    YearOfConstruction = property.YearOfConstruction,
                    DegreeOfCompletionId = property.DegreeOfCompletionId,
                    FloorId = property.FloorId,
                    FloorNumber = property.FloorNumber,
                    Yard = property.Yard,
                    AreaId = property.AreaId,
                    Description = property.Description,
                    PropertyTypeId = property.PropertyTypeId,
                    Location = property.Location,
                    LocationLat = property.LocationLat,
                    LocationLng = property.LocationLng,
                    Owner = property.Owner,
                    Price = property.Price,
                    IsForRent = property.IsForRent,
                    IsForSale = property.IsForSale,
                    Furnished = property.Furnished,
                    Unfurnished = property.Unfurnished,
                    SeaPanorama = property.SeaPanorama,
                    MountainPanorama = property.MountainPanorama,
                    GarageOrParkingSpace = property.GarageOrParkingSpace,
                    AfterRepair = property.AfterRepair,
                    ForRepair = property.ForRepair,
                    InAClosedComplex = property.InAClosedComplex,
                    Gasified = property.Gasified,
                    ExistingImages = property.Images.Select(i => new PropertyImageViewModel
                    {
                        Id = i.Id,
                        ImagePath = i.ImagePath,
                        IsPrimary = i.IsPrimary,
                        DisplayOrder = i.DisplayOrder,
                    }).ToList(),
                };

            return this.View(viewModel);
        }

        [HttpPost("/edit")]
        public async Task<IActionResult> Edit(PropertyViewModel viewModel,  List<IFormFile> imageFiles)
        {
            /*viewModel.ImageFiles ??= imageFiles;*/
            /*var existingProperty = await this.propertyService.GetPropertyByIdAsync(viewModel.Id);*/
            /*if (existingProperty == null)
            {
                return this.NotFound();
            }*/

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
                Images = new List<Services.Property.Models.PropertyImage>(),
            };

            if (viewModel.ExistingImages != null)
            {
                foreach (var img in viewModel.ExistingImages)
                {
                    if (viewModel.DeletedImageIds == null || !viewModel.DeletedImageIds.Contains(img.Id))
                    {
                        property.Images.Add(new Services.Property.Models.PropertyImage
                        {
                            Id = img.Id,
                            ImagePath = img.ImagePath,
                            IsPrimary = img.IsPrimary,
                            DisplayOrder = img.DisplayOrder,
                        });
                    }
                }
            }

            // Handle new image uploads
            if (viewModel.ImageFiles != null && viewModel.ImageFiles.Count > 0)
            {
                int startOrder = property.Images.Any() ? property.Images.Max(i => i.DisplayOrder) + 1 : 0;
                for (int i = 0; i < viewModel.ImageFiles.Count; i++)
                {
                    var imageFile = viewModel.ImageFiles[i];
                    if (imageFile.Length > 0)
                    {
                        var imagePath = await this.SaveImageAsync(imageFile);
                        property.Images.Add(new Services.Property.Models.PropertyImage
                        {
                            ImagePath = imagePath,
                            IsPrimary = !property.Images.Any(), // Primary if no other images
                            DisplayOrder = startOrder + i,
                        });
                    }
                }
            }

            await this.propertyService.UpdatePropertyAsync(property);
            return this.RedirectToAction("Index");
        }

        [HttpGet("/details")]
        public async Task<IActionResult> Details(int id)
        {
            var property = await this.propertyService.GetPropertyByIdAsync(id);
            if (property == null)
            {
                return this.NotFound();
            }

            var viewModel = new PropertyViewModel
            {
                Id = property.Id,
                Name = property.Name,
                Space = property.Space,
                ConstructionTypeId = property.ConstructionTypeId,
                ConstructionTypeName = property.ConstructionTypeName,
                YearOfConstruction = property.YearOfConstruction,
                DegreeOfCompletionId = property.DegreeOfCompletionId,
                DegreeOfCompletionName = property.DegreeOfCompletionName,
                FloorId = property.FloorId,
                FloorName = property.FloorName,
                FloorNumber = property.FloorNumber,
                Yard = property.Yard,
                Description = property.Description,
                PropertyTypeId = property.PropertyTypeId,
                PropertyTypeName = property.PropertyTypeName,
                Location = property.Location,
                LocationLat = property.LocationLat,
                LocationLng = property.LocationLng,
                Owner = property.Owner,
                Price = property.Price,
                IsForRent = property.IsForRent,
                IsForSale = property.IsForSale,
                Furnished = property.Furnished,
                Unfurnished = property.Unfurnished,
                SeaPanorama = property.SeaPanorama,
                MountainPanorama = property.MountainPanorama,
                GarageOrParkingSpace = property.GarageOrParkingSpace,
                AfterRepair = property.AfterRepair,
                ForRepair = property.ForRepair,
                InAClosedComplex = property.InAClosedComplex,
                Gasified = property.Gasified,
                ExistingImages = property.Images
                    .OrderBy(i => i.DisplayOrder)
                    .Select(i => new PropertyImageViewModel
                    {
                        Id = i.Id,
                        ImagePath = i.ImagePath,
                        IsPrimary = i.IsPrimary,
                        DisplayOrder = i.DisplayOrder,
                    }).ToList(),
            };

            return this.View(viewModel);
        }

        [HttpGet("/delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var property = await this.propertyService.GetPropertyByIdAsync(id);
            if (property == null)
            {
                return this.NotFound();
            }

            var viewModel = new PropertyViewModel
                {
                    Id = property.Id,
                    Name = property.Name,
                    Space = property.Space,
                    ConstructionTypeId = property.ConstructionTypeId,
                    ConstructionTypeName = property.ConstructionTypeName,
                    YearOfConstruction = property.YearOfConstruction,
                    DegreeOfCompletionId = property.DegreeOfCompletionId,
                    FloorId = property.FloorId,
                    FloorName = property.FloorName,
                    FloorNumber = property.FloorNumber,
                    Yard = property.Yard,
                    Description = property.Description,
                    PropertyTypeId = property.PropertyTypeId,
                    PropertyTypeName = property.PropertyTypeName,
                    Location = property.Location,
                    LocationLat = property.LocationLat,
                    LocationLng = property.LocationLng,
                    Owner = property.Owner,
                    Price = property.Price!.Value,
                    IsForRent = property.IsForRent,
                    IsForSale = property.IsForSale,
                    Furnished = property.Furnished,
                    Unfurnished = property.Unfurnished,
                    SeaPanorama = property.SeaPanorama,
                    MountainPanorama = property.MountainPanorama,
                    GarageOrParkingSpace = property.GarageOrParkingSpace,
                    AfterRepair = property.AfterRepair,
                    ForRepair = property.ForRepair,
                    InAClosedComplex = property.InAClosedComplex,
                    Gasified = property.Gasified,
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
            var uploadsDir = Path.Combine("wwwroot", "images", "properties");
            Directory.CreateDirectory(uploadsDir);

            var uniqueName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsDir, uniqueName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return uniqueName;
        }
    }