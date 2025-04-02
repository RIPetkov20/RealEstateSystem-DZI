using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class LandlordOrSeller
{
    public int Id { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? Name { get; set; }
    public string? IdentificationNumber { get; set; }
    public int? IdCardNumber { get; set; }
    public DateTime? IssuedOn { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? IssuedBy { get; set; }
    public string? Address { get; set; }
    public int? PhoneNumber { get; set; }
}