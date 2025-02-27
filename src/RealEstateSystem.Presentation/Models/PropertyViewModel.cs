using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class PropertyViewModel
{
    public int Id { get; set; }

    [Required(
    ErrorMessageResourceType = typeof(Common.Properties),
    ErrorMessageResourceName = "PropertyNameIsRequiredErrorMessage")]
    public string? Name { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "AddressIsRequiredErrorMessage")]
    public string? Address { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "OwnerIsRequiredErrorMessage")]
    public string? Owner { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "RentAmountIsRequiredErrorMessage")]
    [Range(0.01, double.MaxValue, ErrorMessageResourceType = typeof(Common.Properties), ErrorMessageResourceName = "RentAmountMustBePositiveNumberIsRequiredErrorMessage")]
    public decimal? RentAmount { get; set; }
}