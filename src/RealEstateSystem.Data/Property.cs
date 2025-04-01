using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class Property
{
    public int Id { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public string? Name { get; set; }
    public decimal? Space { get; set; }
    public int? ConstructionTypeId { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public ConstructionType? ConstructionType { get; set; }
    public int? YearOfConstruction { get; set; }
    public int? DegreeOfCompletionId { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public DegreeOfCompletion? DegreeOfCompletion { get; set; }
    public int? FloorId { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public Floor? Floor { get; set; } // house
    public int? FloorNumber { get; set; } //apart
    public decimal? Yard { get; set; } //house
    [Column(TypeName = "nvarchar(MAX)")]
    public string? Description { get; set; }
    public int? AreaId { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public Area? Area { get; set; }
    public int? PropertyTypeId { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public PropertyType? PropertyType { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public string? Location { get; set; }
    [Column(TypeName = "decimal(12,9)")]
    public decimal? LocationLat { get; set; }
    [Column(TypeName = "decimal(12,9)")]
    public decimal? LocationLng { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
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
    public ICollection<PropertyImage> PropertyImages { get; set; } = new List<PropertyImage>();
    public Guid UserId { get; set; } // Foreign key to ApplicationUser
    public ApplicationUser? User { get; set; }

    public int? PropertyStatusId { get; set; }

    public PropertyStatus? PropertyStatus { get; set; }

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}