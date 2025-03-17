using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Property.Models;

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
        ErrorMessageResourceName = "PropertyAreaIsRequiredErrorMessage")]
    public int? AreaId { get; set; }
    public string? AreaName { get; set; }
    public List<Area> AvailableAreas { get; set; } = new List<Area>();

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "PropertyDescriptionIsRequiredErrorMessage")]
    public string? Description { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "PropertyTypeIsRequiredErrorMessage")]
    public int? PropertyTypeId { get; set; }
    public string? PropertyTypeName { get; set; }
    public List<PropertyType> AvailablePropertyTypes { get; set; } = new List<PropertyType>();

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "PropertyLocationIsRequiredErrorMessage")]
    public string? Location { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "PropertyOwnerIsRequiredErrorMessage")]
    public string? Owner { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "PropertyPriceIsRequiredErrorMessage")]
    [Range(0.01, double.MaxValue, ErrorMessageResourceType = typeof(Common.Properties), ErrorMessageResourceName = "PropertyPriceMustBePositiveNumberIsRequiredErrorMessage")]
    public decimal? Price { get; set; }

    [Required]
    public bool IsForRent { get; set; }
    [Required]
    public bool IsForSale { get; set; }
}