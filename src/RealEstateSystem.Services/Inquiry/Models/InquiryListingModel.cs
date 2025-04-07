using System;

namespace RealEstateSystem.Services.Inquiry.Models;

public class InquiryListingModel
{
    public int Id { get; set; }
    public int? PropertyId { get; set; }
    public string? PropertyName { get; set; } = string.Empty;
    public string? ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? InquiryTypeId { get; set; }
    public string? InquiryTypeName { get; set; } = string.Empty;
    public int? StatusId { get; set; }
    public string? StatusName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public bool IsRead => this.ReadAt.HasValue;
}