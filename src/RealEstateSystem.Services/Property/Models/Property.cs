using System;
using System.Collections.Generic;
using RealEstateSystem.Data;

namespace RealEstateSystem.Services.Property.Models;

public class Property
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal? Space { get; set; }
    public int? ConstructionTypeId { get; set; }

    public string? ConstructionTypeName { get; set; }
    public int? YearOfConstruction { get; set; }
    public int? DegreeOfCompletionId { get; set; }

    public string? DegreeOfCompletionName { get; set; }
    public int? FloorId { get; set; }

    public string? FloorName { get; set; }

    public int? FloorNumber { get; set; }
    public decimal? Yard { get; set; }
    public int? AreaId { get; set; }
    public string? AreaName { get; set; }
    public string? Description { get; set; }
    public int? PropertyTypeId { get; set; }
    public string? PropertyTypeName { get; set; }
    public string? Location { get; set; }
    public decimal? LocationLat { get; set; }
    public decimal? LocationLng { get; set; }
    public string? Owner { get; set; }
    public decimal? Price { get; set; }
    public bool IsForRent { get; set; }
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
    public List<PropertyImage>? PropertyImages { get; set; } = new List<PropertyImage>();
    /*public List<Data.Contract>? Contracts { get; set; } = new List<Data.Contract>();*/
    public Guid UserId { get; set; }
    public int? PropertyStatusId { get; set; }
    public string? PropertyStatusName { get; set; }
}