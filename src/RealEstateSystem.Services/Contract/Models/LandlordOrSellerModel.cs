using System;

namespace RealEstateSystem.Services.Contract.Models;

public class LandlordOrSellerModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? IdentificationNumber { get; set; }
    public int? IdCardNumber { get; set; }
    public DateTime? IssuedOn { get; set; }
    public string? IssuedBy { get; set; }
    public string? Address { get; set; }
    public int? PhoneNumber { get; set; }
}