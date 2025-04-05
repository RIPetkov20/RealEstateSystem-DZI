using System;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class ContractFormViewModel
{
    [Required]
    public int PropertyId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime ContractDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime? ExpiryDate { get; set; }

    [Required]
    public int ContractTypeId { get; set; }

    [DataType(DataType.Currency)]
    public decimal? MonthlyRent { get; set; }

    [DataType(DataType.Currency)]
    public decimal? SecurityDeposit { get; set; }

    [Required]
    [DataType(DataType.Currency)]
    public decimal FinalPriceOrRent { get; set; }

    [Required]
    [DataType(DataType.MultilineText)]
    public string? PaymentTerms { get; set; }

    [DataType(DataType.MultilineText)]
    public string? AdditionalConditions { get; set; }

    [Required]
    public ClientViewModel? Client { get; set; }

    [Required]
    public LandlordOrSellerViewModel? LandlordOrSeller { get; set; }

    [Required]
    public int? PaymentMethodId { get; set; }
}