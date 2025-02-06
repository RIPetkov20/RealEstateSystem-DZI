namespace RealEstateSystem.Services.DTOs;

public class PropertyDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public decimal Price { get; set; }
    public string? Location { get; set; }
}