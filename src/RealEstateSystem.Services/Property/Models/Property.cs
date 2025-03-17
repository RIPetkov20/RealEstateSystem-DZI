namespace RealEstateSystem.Services.Property.Models;

public class Property
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int? AreaId { get; set; }
    public string? AreaName { get; set; }
    public string? Description { get; set; }
    public int? PropertyTypeId { get; set; }
    public string? PropertyTypeName { get; set; }
    public string? Location { get; set; }
    public string? Owner { get; set; }
    public decimal? Price { get; set; }
    public bool IsForRent { get; set; }
    public bool IsForSale { get; set; }
}