namespace RealEstateSystem.Presentation.Models;

public class PropertyImageViewModel
{
    public int Id { get; set; }
    public string? ImagePath { get; set; } = string.Empty;
    /*public bool IsPrimary { get; set; }*/
    public int DisplayOrder { get; set; }
}