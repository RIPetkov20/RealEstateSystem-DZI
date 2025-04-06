using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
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
        ErrorMessageResourceName = "SpaceIsRequiredErrorMessage")]
    public decimal? Space { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "ConstructionTypeIsRequiredErrorMessage")]
    public int? ConstructionTypeId { get; set; }

    public string? ConstructionTypeName { get; set; }

    public List<ConstructionType> AvailableConstructionTypes { get; set; } = new List<ConstructionType>();

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "YearOfConstructionIsRequiredErrorMessage")]
    [Range(1, int.MaxValue)]
    public int? YearOfConstruction { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(Common.Properties),
        ErrorMessageResourceName = "DegreeOfCompletionIsRequiredErrorMessage")]
    public int? DegreeOfCompletionId { get; set; }

    public string? DegreeOfCompletionName { get; set; }

    public List<DegreeOfCompletion> AvailableDegreesOfCompletion { get; set; } = new List<DegreeOfCompletion>();

    public int? FloorId { get; set; }

    public string? FloorName { get; set; }

    public List<Floor> AvailableFloors { get; set; } = new List<Floor>();

    public int? FloorNumber { get; set; }
    public decimal? Yard { get; set; }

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
    public decimal? LocationLat { get; set; }
    public decimal? LocationLng { get; set; }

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

    public bool Furnished { get; set; }
    public bool Unfurnished { get; set; }
    public bool SeaPanorama { get; set; }
    public bool MountainPanorama { get; set; }
    public bool GarageOrParkingSpace { get; set; }
    public bool AfterRepair { get; set; }
    public bool ForRepair { get; set; }
    public bool InAClosedComplex { get; set; }
    public bool Gasified { get; set; }

    public List<IFormFile>? ImageFiles { get; set; } = new List<IFormFile>();

    // Existing images for edit view
    public List<string>? ExistingImagePaths { get; set; } = new List<string>();

    public bool HasActiveContract { get; set; }
    public int? PropertyStatusId { get; set; }
    public string? PropertyStatusName { get; set; }
    // For tracking deleted images during edit
    /*public List<int>? DeletedImageIds { get; set; }*/

    /*public bool IsNew => this.Id == 0;*/
    /*public int? PrimaryImageId { get; set; }*/ // To track which image should be primary
}