using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RealEstateSystem.Presentation.Models;

public class InquiryFormViewModel
{
    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please provide a message")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 1000 characters")]
    public string Message { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select an inquiry type")]
    [Display(Name = "Inquiry Type")]
    public int InquiryTypeId { get; set; }
    public List<SelectListItem> AvailableInquiryTypes { get; set; } = new List<SelectListItem>();
}