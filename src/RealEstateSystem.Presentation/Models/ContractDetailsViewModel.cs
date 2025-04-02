using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class ContractDetailsViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Property")]
    public int PropertyId { get; set; }
    public string? PropertyAddress { get; set; }

    [Required]
    [Display(Name = "Contract Type")]
    public int ContractTypeId { get; set; }
    public string? ContractTypeName { get; set; }

    [Required]
    [Display(Name = "Contract Date")]
    [DataType(DataType.Date)]
    public DateTime ContractDate { get; set; } = DateTime.Now;

    [Display(Name = "Expiry Date")]
    [DataType(DataType.Date)]
    public DateTime? ExpiryDate { get; set; }

    [Required]
    [Display(Name = "Final Price")]
    [DataType(DataType.Currency)]
    public decimal FinalPrice { get; set; }

    // Rental specific
    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Monthly Rent")]
    [DataType(DataType.Currency)]
    public decimal? MonthlyRent { get; set; }

    [Display(Name = "Security Deposit")]
    [DataType(DataType.Currency)]
    public decimal? SecurityDeposit { get; set; }

    [Display(Name = "Rental Period")]
    public int? RentalPeriodId { get; set; }
    public string? RentalPeriodName { get; set; }

    // Sale specific
    [Display(Name = "Closing Date")]
    [DataType(DataType.Date)]
    public DateTime? ClosingDate { get; set; }

    [Display(Name = "Down Payment")]
    [DataType(DataType.Currency)]
    public decimal? DownPayment { get; set; }

    [Display(Name = "Payment Terms")]
    public string? PaymentTerms { get; set; }

    [Display(Name = "Additional Conditions")]
    public string? AdditionalConditions { get; set; }

    [Display(Name = "Status")]
    public int StatusId { get; set; } = 1;
    public string? StatusName { get; set; }

    [Display(Name = "Is Signed")]
    public bool IsSigned { get; set; }

    [Display(Name = "Signed Date")]
    [DataType(DataType.Date)]
    public DateTime? SignedDate { get; set; }

    // Parties collection
    public List<ContractPartyViewModel>? Parties { get; set; } = new List<ContractPartyViewModel>();

    // Legacy fields for backward compatibility - will be mapped from the primary party
    [Display(Name = "Counterparty Name")]
    public string? CounterpartyName { get; set; }

    [Display(Name = "Counterparty Contact")]
    public string? CounterpartyContact { get; set; }
}