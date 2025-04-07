using System;

namespace RealEstateSystem.Presentation.Models;

public class InquiryDetailsViewModel
{
    public int Id { get; set; }
    public int? PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string PropertyLocation { get; set; } = string.Empty;
    public decimal? PropertyPrice { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? InquiryTypeId { get; set; }
    public string? InquiryTypeName { get; set; }
    public int? StatusId { get; set; }
    public string? StatusName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public bool IsRead => this.ReadAt.HasValue;
}