using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class Contract
{
    public int Id { get; set; }

    // Foreign key to Property
    public int PropertyId { get; set; }
    [ForeignKey("PropertyId")]
    public Property? Property { get; set; }

    // The date the contract is signed
    public DateTime ContractDate { get; set; }
    public DateTime? StartDate { get; set; } // both rental and sale
    public decimal? MonthlyRent { get; set; }
    public decimal? SecurityDeposit { get; set; }

    // Optional expiry date (for rentals, etc.)
    public DateTime? ExpiryDate { get; set; }

    // Foreign key to a lookup table for contract types
    public int ContractTypeId { get; set; }
    [ForeignKey("ContractTypeId")]
    public ContractType? ContractType { get; set; }

    // Foreign key for Client details
    public int? ClientId { get; set; }
    [ForeignKey("ClientId")]
    public Client? Client { get; set; }

    // Foreign key for Landlord or Renter details
    public int? LandlordOrSellerId { get; set; }
    [ForeignKey("LandlordOrSellerId")]
    public LandlordOrSeller? LandlordOrSeller { get; set; }

    public decimal FinalPriceOrRent { get; set; }

    // Foreign key to ApplicationUser
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? PaymentTerms { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? AdditionalConditions { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? PaymentMethodId { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
}