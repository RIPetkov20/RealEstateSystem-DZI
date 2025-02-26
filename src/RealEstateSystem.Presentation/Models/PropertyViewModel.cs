using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class PropertyViewModel
{
    public int Id { get; set; }

    [Required(
    ErrorMessageResourceType = typeof(Common.Properties),
    ErrorMessageResourceName = "PropertyNameIsRequiredErrorMessage")]
    public string? Name { get; set; }

    [Required]
    public string? Address { get; set; }

    [Required]
    public string? Owner { get; set; }

    [Required]
    public decimal RentAmount { get; set; }
}