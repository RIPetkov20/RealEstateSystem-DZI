using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Data;

public class PartyType
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string? Name { get; set; }
}