using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class PropertyInquiry
{
    [Key]
    public int Id { get; set; }

    public int? PropertyId { get; set; }
    [ForeignKey("PropertyId")]
    public Property? Property { get; set; }

    public Guid? ClientId { get; set; }
    [ForeignKey("ClientId")]
    public ApplicationUser? Client { get; set; }

    public Guid PropertyManagerId { get; set; }

    [Required]
    public string Message { get; set; } = string.Empty;

    public int? InquiryTypeId { get; set; }
    [ForeignKey("InquiryTypeId")]
    public InquiryTypeEntity? InquiryType { get; set; }

    public int? StatusId { get; set; }
    [ForeignKey("StatusId")]
    public InquiryStatusEntity? Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }
}