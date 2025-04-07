using System;

namespace RealEstateSystem.Services.Inquiry.Models;

public class InquiryDetailsModel
{
    public int Id { get; set; }
    public int? PropertyId { get; set; }
    public string? PropertyName { get; set; } = string.Empty;
    public string PropertyLocation { get; set; } = string.Empty;
    public decimal? PropertyPrice { get; set; }
    public string? ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? InquiryTypeId { get; set; }
    public string? InquiryTypeName { get; set; } = string.Empty;
    public int? StatusId { get; set; }
    public string? StatusName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}