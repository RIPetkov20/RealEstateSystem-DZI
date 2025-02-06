namespace RealEstateSystem.Presentation.Models;

public class PropertyViewModel
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public decimal Price { get; set; }
    public string? Location { get; set; }
    public string DisplayPrice => $"{this.Price:C}";
}