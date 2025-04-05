using System;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class LandlordOrSellerViewModel
{
    public int Id { get; set; }

    public bool IsLegalEntity { get; set; }

    public int EntityTypeId { get; set; }

    // Common fields for both natural persons and legal entities
    [Required]
    public string? Name { get; set; }

    [Required]
    public string? Address { get; set; }

    [Required]
    public int? PhoneNumber { get; set; }

    public int? IdentificationNumber { get; set; }

    public string? IdCardNumber { get; set; }

    [DataType(DataType.Date)]
    public DateTime? IssuedOn { get; set; }
    public string? IssuedBy { get; set; }

    public string? UIC { get; set; }

    public string? RepresentativeOfficeName { get; set; }
}