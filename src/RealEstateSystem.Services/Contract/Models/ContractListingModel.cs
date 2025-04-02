using System;

namespace RealEstateSystem.Services.Contract.Models;

public class ContractListingModel
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public DateTime ContractDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? ContractTypeName { get; set; }
    public string? ClientName { get; set; }
    public decimal FinalPriceOrRent { get; set; }
}