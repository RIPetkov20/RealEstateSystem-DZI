using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RealEstateSystem.Data;

public class LandlordOrSellerConfiguration : IEntityTypeConfiguration<LandlordOrSeller>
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