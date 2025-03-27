using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateSystem.Data;

public class PropertyImage
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property? Property { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public string? ImagePath { get; set; }
    public bool IsPrimary { get; set; } // To mark the main image
    public int DisplayOrder { get; set; }
}
