namespace RealEstateSystem.Presentation.Models;

public class PropertyViewModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Owner { get; set; }
    public decimal RentAmount { get; set; }
}