using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class ContractStatus
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string? Name { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }

    // Navigation property
    public ICollection<Contract>? Contracts { get; set; }
}