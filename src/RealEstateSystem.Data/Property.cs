namespace RealEstateSystem.Data;

public class Property
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Location { get; set; }
    public decimal Price { get; set; }
    public string? PropertyType { get; set; }
    public string? Status { get; set; }
}