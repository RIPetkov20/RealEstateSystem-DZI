using System;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class ContractIndexViewModel
{
    public int Id { get; set; }

    public string? PropertyName { get; set; }

    [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
    public DateTime ContractDate { get; set; }

    [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
    public DateTime? ExpiryDate { get; set; }

    public string? ContractTypeName { get; set; }

    public string? ClientName { get; set; }

    [DisplayFormat(DataFormatString = "{0:C}")]
    public decimal FinalPriceOrRent { get; set; }
}