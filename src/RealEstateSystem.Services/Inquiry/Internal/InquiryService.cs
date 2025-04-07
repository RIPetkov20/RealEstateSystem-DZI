using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Essentials.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Inquiry.Contract;
using RealEstateSystem.Services.Inquiry.Models;

namespace RealEstateSystem.Services.Inquiry.Internal;

internal class InquiryService : IInquiryService
{
    private readonly RealEstateDbContext context;
    private readonly IHttpContextAccessor httpContextAccessor;

    public InquiryService(RealEstateDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        this.context = context;
        this.httpContextAccessor = httpContextAccessor;
    }

    public async Task<IEnumerable<InquiryListingModel>> GetAllForPropertyManagerAsync()
    {
        var userId = this.GetCurrentUserId();

        var inquiries = await this.context.PropertyInquiries
            .Include(pi => pi.Property)
            .Include(pi => pi.Client)
            .Include(pi => pi.InquiryType)
            .Include(pi => pi.Status)
            .Where(pi => pi.PropertyManagerId == userId)
            .OrderByDescending(pi => pi.CreatedAt)
            .Select(pi => new InquiryListingModel
            {
                Id = pi.Id,
                PropertyId = pi.PropertyId,
                PropertyName = pi.Property!.Name,
                ClientName = pi.Client!.UserName,
                ClientEmail = pi.Client.Email!,
                Message = pi.Message,
                InquiryTypeId = pi.InquiryTypeId,
                InquiryTypeName = pi.InquiryType!.Name,
                StatusId = pi.StatusId,
                StatusName = pi.Status!.Name,
                CreatedAt = pi.CreatedAt,
                ReadAt = pi.ReadAt,
            })
            .ToListAsync();

        return inquiries;
    }

    public async Task<IEnumerable<InquiryListingModel>> GetAllForClientAsync()
    {
        var userId = this.GetCurrentUserId();

        var inquiries = await this.context.PropertyInquiries
            .Include(pi => pi.Property)
            .Include(pi => pi.InquiryType)
            .Include(pi => pi.Status)
            .Where(pi => pi.ClientId == userId)
            .OrderByDescending(pi => pi.CreatedAt)
            .Select(pi => new InquiryListingModel
            {
                Id = pi.Id,
                PropertyId = pi.PropertyId,
                PropertyName = pi.Property!.Name,
                ClientName = pi.Client!.UserName,
                ClientEmail = pi.Client.Email!,
                Message = pi.Message,
                InquiryTypeId = pi.InquiryTypeId,
                InquiryTypeName = pi.InquiryType!.Name,
                StatusId = pi.StatusId,
                StatusName = pi.Status!.Name,
                CreatedAt = pi.CreatedAt,
                ReadAt = pi.ReadAt,
            })
            .ToListAsync();

        return inquiries;
    }

    public async Task<InquiryDetailsModel> GetByIdAsync(int id)
    {
        var userId = this.GetCurrentUserId();
        var userRoles = await this.GetUserRolesAsync();

        var query = this.context.PropertyInquiries
            .Include(pi => pi.Property)
            .Include(pi => pi.Client)
            .Include(pi => pi.InquiryType)
            .Include(pi => pi.Status)
            .AsQueryable();

        if (userRoles.Contains("PropertyManager"))
        {
            query = query.Where(pi => pi.PropertyManagerId == userId);
        }
        else if (userRoles.Contains("Client"))
        {
            query = query.Where(pi => pi.ClientId == userId);
        }

        var inquiry = await query
            .Where(pi => pi.Id == id)
            .Select(pi => new InquiryDetailsModel
            {
                Id = pi.Id,
                PropertyId = pi.PropertyId,
                PropertyName = pi.Property!.Name,
                PropertyLocation = pi.Property.Location!,
                PropertyPrice = pi.Property.Price,
                ClientName = pi.Client!.UserName,
                ClientEmail = pi.Client.Email!,
                ClientPhone = pi.Client.PhoneNumber!,
                Message = pi.Message,
                InquiryTypeId = pi.InquiryTypeId,
                InquiryTypeName = pi.InquiryType!.Name,
                StatusId = pi.StatusId,
                StatusName = pi.Status!.Name,
                CreatedAt = pi.CreatedAt,
                ReadAt = pi.ReadAt,
            })
            .FirstOrDefaultAsync();

        return inquiry!;
    }

    public async Task<int> CreateAsync(InquiryFormModel model)
    {
        var userId = this.GetCurrentUserId();

        var property = await this.context.Properties
            .FirstOrDefaultAsync(p => p.Id == model.PropertyId);

        if (property == null)
        {
            throw new InvalidOperationException($"Property with ID {model.PropertyId} not found.");
        }

        var inquiry = new PropertyInquiry
        {
            PropertyId = model.PropertyId,
            ClientId = userId,
            PropertyManagerId = property.UserId,
            Message = model.Message,
            InquiryTypeId = model.InquiryTypeId,
            StatusId = 1,
            CreatedAt = DateTime.UtcNow,
        };

        await this.context.PropertyInquiries.AddAsync(inquiry);
        await this.context.SaveChangesAsync();

        return inquiry.Id;
    }

    public async Task UpdateStatusAsync(int id, int statusId)
    {
        var userId = this.GetCurrentUserId();

        var inquiry = await this.context.PropertyInquiries
            .Where(pi => pi.Id == id && pi.PropertyManagerId == userId)
            .FirstOrDefaultAsync();

        if (inquiry == null)
        {
            throw new InvalidOperationException($"Inquiry with ID {id} not found or doesn't belong to current user.");
        }

        inquiry.StatusId = statusId;

        if (statusId == 2 && !inquiry.ReadAt.HasValue)
        {
            inquiry.ReadAt = DateTime.UtcNow;
        }

        await this.context.SaveChangesAsync();
    }

    public async Task<StandardResult> DeleteAsync(int id)
    {
        var userId = this.GetCurrentUserId();
        var userRoles = await this.GetUserRolesAsync();

        var query = this.context.PropertyInquiries.AsQueryable();

        if (userRoles.Contains("PropertyManager"))
        {
            query = query.Where(pi => pi.PropertyManagerId == userId);
        }
        else if (userRoles.Contains("Client"))
        {
            query = query.Where(pi => pi.ClientId == userId);
        }

        var inquiry = await query
            .Where(pi => pi.Id == id)
            .FirstOrDefaultAsync();

        if (inquiry == null)
        {
            return StandardResult.UnsuccessfulResult("Inquiry not found or you don't have permission to delete it");
        }

        this.context.PropertyInquiries.Remove(inquiry);
        await this.context.SaveChangesAsync();

        return StandardResult.SuccessfulResult();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        var userId = this.GetCurrentUserId();
        var userRoles = await this.GetUserRolesAsync();

        var query = this.context.PropertyInquiries.AsQueryable();

        if (userRoles.Contains("PropertyManager"))
        {
            query = query.Where(pi => pi.PropertyManagerId == userId);
        }
        else if (userRoles.Contains("Client"))
        {
            query = query.Where(pi => pi.ClientId == userId);
        }

        return await query.AnyAsync(pi => pi.Id == id);
    }

    public async Task<int> GetUnreadInquiriesCountAsync()
    {
        var userId = this.GetCurrentUserId();
        var userRoles = await this.GetUserRolesAsync();

        if (userRoles.Contains("PropertyManager"))
        {
            return await this.context.PropertyInquiries
                .CountAsync(pi => pi.PropertyManagerId == userId && pi.ReadAt == null);
        }

        return 0;
    }

    public async Task MarkAsReadAsync(int id)
    {
        var userId = this.GetCurrentUserId();

        var inquiry = await this.context.PropertyInquiries
            .Where(pi => pi.Id == id && pi.PropertyManagerId == userId)
            .FirstOrDefaultAsync();

        if (inquiry == null)
        {
            throw new InvalidOperationException($"Inquiry with ID {id} not found or doesn't belong to current user.");
        }

        if (!inquiry.ReadAt.HasValue)
        {
            inquiry.ReadAt = DateTime.UtcNow;
            inquiry.StatusId = 2;
            await this.context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<InquiryTypeModel>> GetInquiryTypesAsync()
    {
        return await this.context.InquiryTypes
            .Select(t => new InquiryTypeModel
            {
                Id = t.Id,
                Name = t.Name!,
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<InquiryStatusModel>> GetInquiryStatusesAsync()
    {
        return await this.context.InquiryStatuses
            .Select(s => new InquiryStatusModel
            {
                Id = s.Id,
                Name = s.Name!,
            })
            .ToListAsync();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = this.httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }

        return Guid.Parse(userIdClaim.Value);
    }

    private async Task<List<string>> GetUserRolesAsync()
    {
        var userId = this.GetCurrentUserId();

        var userRoles = await (from ur in this.context.UserRoles
            join r in this.context.Roles on ur.RoleId equals r.Id
            where ur.UserId == userId
            select r.Name).ToListAsync();

        return userRoles;
    }
}