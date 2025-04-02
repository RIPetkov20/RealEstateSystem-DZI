using System;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Services.Contract.Models;

public class ContractFormModel
{
    [Required]
    public int PropertyId { get; set; }

    [Required]
    [Display(Name = "Contract Date")]
    public DateTime ContractDate { get; set; }

    [Display(Name = "Start Date")]
    public DateTime? StartDate { get; set; }

    [Display(Name = "Expiry Date")]
    public DateTime? ExpiryDate { get; set; }

    [Required]
    [Display(Name = "Contract Type")]
    public int ContractTypeId { get; set; }

    [Display(Name = "Monthly Rent")]
    public decimal? MonthlyRent { get; set; }

    [Display(Name = "Security Deposit")]
    public decimal? SecurityDeposit { get; set; }

    [Required]
    [Display(Name = "Final Price / Rent")]
    public decimal FinalPriceOrRent { get; set; }

    [Display(Name = "Payment Terms")]
    public string? PaymentTerms { get; set; }

    [Display(Name = "Additional Conditions")]
    public string? AdditionalConditions { get; set; }

    [Required]
    public ClientModel? Client { get; set; }

    [Required]
    public LandlordOrSellerModel? LandlordOrSeller { get; set; }
}