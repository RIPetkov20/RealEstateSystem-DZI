using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.Identity.Constants;
using RealEstateSystem.Services.Inquiry.Contract;

namespace RealEstateSystem.Presentation.Controllers;

[Authorize(Roles = nameof(DefaultRoles.Client), AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class AvailablePropertiesController : Controller
{
    private readonly RealEstateDbContext context;
    private readonly IInquiryService inquiryService;
    private readonly int pageSize = 12;

    public AvailablePropertiesController(
        RealEstateDbContext context,
        IInquiryService inquiryService)
    {
        this.context = context;
        this.inquiryService = inquiryService;
    }

    [HttpGet("/availableProperties")]
    public async Task<IActionResult> Index(int? areaId, int? propertyTypeId, int page = 1)
    {
        var availableProperties = await this.context.Properties
            .Include(p => p.Area)
            .Include(p => p.PropertyType)
            .Include(p => p.PropertyStatus)
            .Include(p => p.PropertyImages)
            .Where(p => p.PropertyStatusId == 1 || p.PropertyStatusId == 4 || p.PropertyStatusId == 5)
            .ToListAsync();

        if (areaId.HasValue)
        {
            availableProperties = availableProperties.Where(p => p.AreaId == areaId).ToList();
        }

        if (propertyTypeId.HasValue)
        {
            availableProperties = availableProperties.Where(p => p.PropertyTypeId == propertyTypeId).ToList();
        }

        var totalItems = availableProperties.Count;

        var pagedProperties = availableProperties
            .Skip((page - 1) * this.pageSize)
            .Take(this.pageSize)
            .ToList();

        var viewModels = pagedProperties.Select(property => new PropertyViewModel
        {
            Id = property.Id,
            Name = property.Name,
            Description = property.Description,
            AreaId = property.AreaId,
            AreaName = property.Area?.Name,
            PropertyTypeId = property.PropertyTypeId,
            PropertyTypeName = property.PropertyType?.Name,
            Location = property.Location,
            Owner = property.Owner,
            Price = property.Price,
            IsForRent = property.IsForRent,
            IsForSale = property.IsForSale,
            PropertyStatusId = property.PropertyStatusId,
            PropertyStatusName = property.PropertyStatus?.Name,
            ExistingImagePaths = property.PropertyImages
                .Select(pi => pi.ImagePath ?? string.Empty)
                .Where(path => !string.IsNullOrEmpty(path))
                .ToList(),
        }).ToList();

        var areas = await this.context.Areas.ToListAsync();
        var propertyTypes = await this.context.PropertyTypes.ToListAsync();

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

    [HttpGet("/available/details/{id}")]
    public async Task<IActionResult> Details(int id)
    {
        var property = await this.context.Properties
            .Include(p => p.Area)
            .Include(p => p.PropertyType)
            .Include(p => p.ConstructionType)
            .Include(p => p.DegreeOfCompletion)
            .Include(p => p.Floor)
            .Include(p => p.PropertyStatus)
            .Include(p => p.PropertyImages)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (property == null)
        {
            return this.NotFound();
        }

        if (property.PropertyStatusId != 1 && property.PropertyStatusId != 4 && property.PropertyStatusId != 5)
        {
            return this.NotFound();
        }

        var viewModel = new PropertyViewModel
        {
            Id = property.Id,
            Name = property.Name,
            Space = property.Space,
            ConstructionTypeId = property.ConstructionTypeId,
            ConstructionTypeName = property.ConstructionType?.Name,
            YearOfConstruction = property.YearOfConstruction,
            DegreeOfCompletionId = property.DegreeOfCompletionId,
            DegreeOfCompletionName = property.DegreeOfCompletion?.Name,
            FloorId = property.FloorId,
            FloorName = property.Floor?.Name,
            FloorNumber = property.FloorNumber,
            Yard = property.Yard,
            AreaId = property.AreaId,
            AreaName = property.Area?.Name,
            Description = property.Description,
            PropertyTypeId = property.PropertyTypeId,
            PropertyTypeName = property.PropertyType?.Name,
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
            PropertyStatusId = property.PropertyStatusId,
            PropertyStatusName = property.PropertyStatus?.Name,
            ExistingImagePaths = property.PropertyImages
                .Select(pi => pi.ImagePath ?? string.Empty)
                .Where(path => !string.IsNullOrEmpty(path))
                .ToList(),
        };

        return this.View(viewModel);
    }

    [HttpGet("/available/inquiry/{id}")]
    public async Task<IActionResult> CreateInquiry(int id)
    {
        var property = await this.context.Properties
            .FirstOrDefaultAsync(p => p.Id == id);

        if (property == null)
        {
            return this.NotFound();
        }

        if (property.PropertyStatusId != 1 && property.PropertyStatusId != 4 && property.PropertyStatusId != 5)
        {
            return this.NotFound();
        }

        var model = new InquiryFormViewModel
        {
            PropertyId = property.Id,
            PropertyName = property.Name!,
        };

        var inquiryTypes = await this.inquiryService.GetInquiryTypesAsync();
        model.AvailableInquiryTypes = inquiryTypes.Select(t => new SelectListItem
        {
            Value = t.Id.ToString(),
            Text = t.Name,
        }).ToList();

        if (property.IsForRent || property.PropertyStatusId == 5)
        {
            model.InquiryTypeId = 1;
        }
        else if (property.IsForSale || property.PropertyStatusId == 4)
        {
            model.InquiryTypeId = 2;
        }

        return this.View(model);
    }

    [HttpPost("/available/inquiry/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInquiry(int id, InquiryFormViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            var inquiryTypes = await this.inquiryService.GetInquiryTypesAsync();
            model.AvailableInquiryTypes = inquiryTypes.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.Name,
                Selected = t.Id == model.InquiryTypeId,
            }).ToList();

            return this.View(model);
        }

        var property = await this.context.Properties
            .FirstOrDefaultAsync(p => p.Id == id);

        if (property == null)
        {
            return this.NotFound();
        }

        if (property.PropertyStatusId != 1 && property.PropertyStatusId != 4 && property.PropertyStatusId != 5)
        {
            return this.NotFound();
        }

        try
        {
            var inquiryModel = new Services.Inquiry.Models.InquiryFormModel
            {
                PropertyId = id,
                Message = model.Message,
                InquiryTypeId = model.InquiryTypeId,
            };

            await this.inquiryService.CreateAsync(inquiryModel);

            //this.TempData["MessageText"] = "Your inquiry has been sent successfully!";
            //this.TempData["MessageVariant"] = "success";
            return this.RedirectToAction(nameof(this.Index));
        }
        catch (Exception ex)
        {
            this.ModelState.AddModelError(string.Empty, $"Error creating inquiry: {ex.Message}");

            var inquiryTypes = await this.inquiryService.GetInquiryTypesAsync();
            model.AvailableInquiryTypes = inquiryTypes.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.Name,
                Selected = t.Id == model.InquiryTypeId,
            }).ToList();

            return this.View(model);
        }
    }

    [HttpGet("/inquiries")]
    public async Task<IActionResult> MyInquiries(int page = 1)
    {
        var inquiries = await this.inquiryService.GetAllForClientAsync();

        var totalItems = inquiries.Count();

        var pagedInquiries = inquiries
            .Skip((page - 1) * this.pageSize)
            .Take(this.pageSize)
            .ToList();

        var viewModels = pagedInquiries.Select(inquiry => new InquiryListItemViewModel
        {
            Id = inquiry.Id,
            PropertyId = inquiry.PropertyId,
            PropertyName = inquiry.PropertyName!,
            ClientName = inquiry.ClientName!,
            ClientEmail = inquiry.ClientEmail,
            Message = inquiry.Message,
            InquiryTypeId = inquiry.InquiryTypeId,
            InquiryTypeName = inquiry.InquiryTypeName,
            StatusId = inquiry.StatusId,
            StatusName = inquiry.StatusName,
            CreatedAt = inquiry.CreatedAt,
            ReadAt = inquiry.ReadAt,
        }).ToList();

        var model = new InquiryListViewModel
        {
            Inquiries = viewModels,
            PagingInfo = new PagingInfo
            {
                CurrentPage = page,
                ItemsPerPage = this.pageSize,
                TotalItems = totalItems,
            },
        };

        return this.View(model);
    }

    [HttpGet("/inquiries/details/{id}")]
    public async Task<IActionResult> InquiryDetails(int id)
    {
        var exists = await this.inquiryService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        var inquiry = await this.inquiryService.GetByIdAsync(id);

        var viewModel = new InquiryDetailsViewModel
        {
            Id = inquiry.Id,
            PropertyId = inquiry.PropertyId,
            PropertyName = inquiry.PropertyName!,
            PropertyLocation = inquiry.PropertyLocation,
            PropertyPrice = inquiry.PropertyPrice,
            ClientName = inquiry.ClientName!,
            ClientEmail = inquiry.ClientEmail,
            ClientPhone = inquiry.ClientPhone,
            Message = inquiry.Message,
            InquiryTypeId = inquiry.InquiryTypeId,
            InquiryTypeName = inquiry.InquiryTypeName,
            StatusId = inquiry.StatusId,
            StatusName = inquiry.StatusName,
            CreatedAt = inquiry.CreatedAt,
            ReadAt = inquiry.ReadAt,
        };

        return this.View(viewModel);
    }
}