using System;

namespace RealEstateSystem.Data;

public class Contract
{
    public int Id { get; set; }

    // Parties Involved
    public string? BuyerName { get; set; } // Name of the buyer
    public string? BuyerEmail { get; set; } // Email of the buyer
    public string? BuyerPhone { get; set; } // Phone number of the buyer
    public string? SellerName { get; set; } // Name of the seller
    public string? SellerEmail { get; set; } // Email of the seller
    public string? SellerPhone { get; set; } // Phone number of the seller
    public string? OtherParties { get; set; } // Any other relevant parties (e.g., agents, lawyers)

    // Property Description
    public int PropertyId { get; set; } // Foreign key to Property
    public Property? Property { get; set; } // Navigation property
    public string? PropertyAddress { get; set; } // Full address of the property
    public string? LegalDescription { get; set; } // Legal description of the property (e.g., lot number, parcel ID)

    // Purchase Price and Terms
    public decimal PurchasePrice { get; set; } // Total purchase price
    public string? PaymentTerms { get; set; } // Payment terms (e.g., lump sum, installments)
    public string? Contingencies { get; set; } // Any contingencies (e.g., inspection, financing)

    // Contract Duration
    public DateTime StartDate { get; set; } // Start date of the contract
    public DateTime EndDate { get; set; } // End date of the contract
    public DateTime ClosingDate { get; set; } // Date when the transaction will be finalized

    // Additional Details
    public bool IsRental { get; set; } // True for rental, False for sale
    public string? ContractTerms { get; set; } // Additional terms and conditions

    public Guid UserId { get; set; } // Foreign key to ApplicationUser
    public ApplicationUser? User { get; set; }
}