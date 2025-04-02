using System;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class ContractPartyViewModel
{
    public int Id { get; set; }

    public int ContractId { get; set; }

    [Required]
    [Display(Name = "Party Type")]
    public int PartyTypeId { get; set; }
    public string? PartyTypeName { get; set; }

    [Required]
    [Display(Name = "Party Role")]
    public int PartyRoleId { get; set; }
    public string? PartyRoleName { get; set; }

    [Required]
    [Display(Name = "Name")]
    public string? Name { get; set; }

    [Display(Name = "Identification")]
    public string? Identification { get; set; }

    [Display(Name = "Email")]
    [EmailAddress]
    public string? Email { get; set; }

    [Display(Name = "Phone")]
    [Phone]
    public string? Phone { get; set; }

    [Display(Name = "Address")]
    public string? Address { get; set; }

    [Display(Name = "Is Legal Entity")]
    public bool IsLegalEntity { get; set; }

    [Display(Name = "Company Name")]
    public string? CompanyName { get; set; }

    [Display(Name = "Registration Number")]
    public string? CompanyRegistrationNumber { get; set; }

    [Display(Name = "Has Representative")]
    public bool HasRepresentative { get; set; }

    [Display(Name = "Representative Name")]
    public string? RepresentativeName { get; set; }

    [Display(Name = "Representative Title")]
    public string? RepresentativeTitle { get; set; }

    [Display(Name = "Has Signed")]
    public bool HasSigned { get; set; }

    [Display(Name = "Signature Date")]
    [DataType(DataType.Date)]
    public DateTime? SignatureDate { get; set; }
}