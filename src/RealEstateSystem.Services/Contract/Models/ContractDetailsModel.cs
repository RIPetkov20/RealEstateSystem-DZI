using System;

namespace RealEstateSystem.Services.Contract.Models;

public class ContractDetailsModel
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public DateTime ContractDate { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int ContractTypeId { get; set; }
    public string? ContractTypeName { get; set; }
    public decimal? MonthlyRent { get; set; }
    public decimal? SecurityDeposit { get; set; }
    public decimal FinalPriceOrRent { get; set; }
    public string? PaymentTerms { get; set; }
    public string? AdditionalConditions { get; set; }
    public ClientModel? Client { get; set; }
    public LandlordOrSellerModel? LandlordOrSeller { get; set; }

    public int? PaymentMethodId { get; set; }
    public string? PaymentMethodName { get; set; }
}