using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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
    public int? IdentificationNumber { get; set; }
    public string? IdCardNumber { get; set; }
    public DateTime? IssuedOn { get; set; }
    [Column(TypeName = "nvarchar(MAX)")]
    public string? IssuedBy { get; set; }

    // Fields specific to legal entities
    public string? UIC { get; set; } // Unique Identification Code
    [Column(TypeName = "nvarchar(MAX)")]
    public string? RepresentativeOfficeName { get; set; }
    internal class LandlordOrSellerConfiguration : IEntityTypeConfiguration<LandlordOrSeller>
    {
        public void Configure(EntityTypeBuilder<LandlordOrSeller> builder)
        {
            builder.Property(c => c.IsLegalEntity)
                .HasDefaultValue(false);

            builder.Property(c => c.Name)
                .IsRequired();

            // Natural person fields are required only if not a legal entity
            builder.Property(c => c.IdentificationNumber)
                .IsRequired(false);

            // Legal entity fields are required only if IsLegalEntity is true
            builder.Property(c => c.UIC)
                .IsRequired(false);

            builder.Property(c => c.RepresentativeOfficeName)
                .IsRequired(false);
        }
    }
}