namespace RealEstateSystem.Services.Property.Models;

public class PropertyImage
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? ImagePath { get; set; }
    /*public bool IsPrimary { get; set; }*/ // To mark the main image
    /*public int DisplayOrder { get; set; }*/ // For ordering images
}