using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class ContractDetailsViewModel
{
    public int Id { get; set; }

    public string? PropertyName { get; set; }

    [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
    public DateTime ContractDate { get; set; }

    [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
    public DateTime? StartDate { get; set; }

    [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
    public DateTime? ExpiryDate { get; set; }

    public string? ContractTypeName { get; set; }

    [DisplayFormat(DataFormatString = "{0:C}")]
    public decimal? MonthlyRent { get; set; }

    [DisplayFormat(DataFormatString = "{0:C}")]
    public decimal? SecurityDeposit { get; set; }

    [DisplayFormat(DataFormatString = "{0:C}")]
    public decimal FinalPriceOrRent { get; set; }

    public string? PaymentTerms { get; set; }

    public string? AdditionalConditions { get; set; }

    public ClientViewModel? Client { get; set; }
    public LandlordOrSellerViewModel? LandlordOrSeller { get; set; }
    public int? PaymentMethodId { get; set; }
    public string? PaymentMethodName { get; set; }
}