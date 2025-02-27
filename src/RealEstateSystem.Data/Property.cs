using System;

namespace RealEstateSystem.Data;

public class Property
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Owner { get; set; }
    public decimal? RentAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}