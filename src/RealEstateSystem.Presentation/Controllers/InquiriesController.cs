using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.Identity.Constants;
using RealEstateSystem.Services.Inquiry.Contract;

namespace RealEstateSystem.Presentation.Controllers;

[Authorize(Roles = nameof(DefaultRoles.PropertyManager), AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class InquiriesController : Controller
{
    private readonly IInquiryService inquiryService;
    private readonly int pageSize = 10;

    public InquiriesController(IInquiryService inquiryService)
    {
        this.inquiryService = inquiryService;
    }

    [HttpGet("inquiries/property-manager")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var inquiries = await this.inquiryService.GetAllForPropertyManagerAsync();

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

    [HttpGet("inquiries/property-manager/details/{id}")]
    public async Task<IActionResult> Details(int id)
    {
        var exists = await this.inquiryService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        await this.inquiryService.MarkAsReadAsync(id);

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

        var statuses = await this.inquiryService.GetInquiryStatusesAsync();
        this.ViewBag.Statuses = statuses.Select(s => new SelectListItem
        {
            Value = s.Id.ToString(),
            Text = s.Name,
            Selected = s.Id == viewModel.StatusId,
        }).ToList();

        return this.View(viewModel);
    }

    [HttpPost("inquiries/property-manager/update-status/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, int statusId)
    {
        var exists = await this.inquiryService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        try
        {
            await this.inquiryService.UpdateStatusAsync(id, statusId);
            return this.RedirectToAction(nameof(this.Details), new { id });
        }
        catch (Exception ex)
        {
            this.TempData["MessageText"] = $"Error updating inquiry status: {ex.Message}";
            this.TempData["MessageVariant"] = "danger";
            return this.RedirectToAction(nameof(this.Details), new { id });
        }
    }

    [HttpDelete("inquiries/{id}")]
    public async Task<IActionResult> ConfirmDelete(int id)
    {
        return this.Ok(await this.inquiryService.DeleteAsync(id));
    }
}