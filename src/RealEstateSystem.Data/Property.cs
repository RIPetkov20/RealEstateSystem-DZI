using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class Property
{
    public int Id { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? Name { get; set; }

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

    [Column(TypeName = "nvarchar(MAX)")]
    public string? Owner { get; set; }

    public decimal? Price { get; set; }
    public bool IsForRent { get; set; }
    public bool IsForSale { get; set; }
}