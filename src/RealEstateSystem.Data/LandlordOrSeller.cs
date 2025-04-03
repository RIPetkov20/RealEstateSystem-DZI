using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class LandlordOrSeller
{
    public int Id { get; set; }

    public bool IsLegalEntity { get; set; }

    // Fields for both natural persons and legal entities
    [Column(TypeName = "nvarchar(MAX)")]
    public string? Name { get; set; }
    public string? Address { get; set; }
    public int? PhoneNumber { get; set; }

    // Fields specific to natural persons
    public string? IdentificationNumber { get; set; }
    public int? IdCardNumber { get; set; }
    public DateTime? IssuedOn { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public string? IssuedBy { get; set; }

    // Fields specific to legal entities
    public string? UIC { get; set; } // Unique Identification Code
    [Column(TypeName = "nvarchar(MAX)")]
    public string? RepresentativeOfficeName { get; set; }
}