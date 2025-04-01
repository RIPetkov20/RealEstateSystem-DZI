using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class ContractStatus
{
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(50)")]
    public string? Name { get; set; } // Available, Rented, Sold
}