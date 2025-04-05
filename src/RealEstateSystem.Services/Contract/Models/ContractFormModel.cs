using System;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Services.Contract.Models;

public class ContractFormModel
{
    [Required]
    public int PropertyId { get; set; }

    [Required]
    public DateTime ContractDate { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    [Required]
    public int ContractTypeId { get; set; }

    public decimal? MonthlyRent { get; set; }

    public decimal? SecurityDeposit { get; set; }

    [Required]
    public decimal FinalPriceOrRent { get; set; }

    public string? PaymentTerms { get; set; }

    public string? AdditionalConditions { get; set; }

    [Required]
    public ClientModel? Client { get; set; }

    [Required]
    public LandlordOrSellerModel? LandlordOrSeller { get; set; }

    [Required]
    public int? PaymentMethodId { get; set; }
}