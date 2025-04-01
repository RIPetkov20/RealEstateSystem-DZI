using System;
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

    // Optional expiry date (for rentals, etc.)
    public DateTime? ExpiryDate { get; set; }

    // Foreign key to a lookup table for contract types
    public int ContractTypeId { get; set; }
    [ForeignKey("ContractTypeId")]
    public ContractType? ContractType { get; set; }

    // Extra fields (buyer/renter details)
    [Column(TypeName = "nvarchar(MAX)")]
    public string? CounterpartyName { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public string? CounterpartyContact { get; set; }

    // The current status of the contract
    public int? ContractStatusId { get; set; }
    public ContractStatus? ContractStatus { get; set; }
    public Guid UserId { get; set; } // Foreign key to ApplicationUser
    public ApplicationUser? User { get; set; }
}