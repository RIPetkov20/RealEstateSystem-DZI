using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RealEstateSystem.Data;

public class RealEstateDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public RealEstateDbContext(DbContextOptions<RealEstateDbContext> options)
        : base(options)
    {
    }

    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    public DbSet<Property> Properties { get; set; }
    public DbSet<PropertyType> PropertyTypes { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    public DbSet<Area> Areas { get; set; }
    public DbSet<ConstructionType> ConstructionTypes { get; set; }
    public DbSet<DegreeOfCompletion> DegreesOfCompletion { get; set; }
    public DbSet<Floor> Floors { get; set; }
    public DbSet<PropertyImage> PropertyImages { get; set; }
    public DbSet<ContractStatus> ContractStatuses { get; set; }
    public DbSet<ContractType> ContractTypes { get; set; }
    public DbSet<PartyType> PartyTypes { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<LandlordOrSeller> LandlordOrSellers { get; set; }
    public DbSet<PropertyStatus> PropertyStatuses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // This is crucial for Identity configurations
        // Configure Property-PropertyImage relationship
        modelBuilder.Entity<PropertyImage>()
            .HasOne(p => p.Property)
            .WithMany(p => p.PropertyImages)
            .HasForeignKey(p => p.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
        // Optional: Customize Identity table names (if needed)
        modelBuilder.Entity<ApplicationUser>(b =>
        {
            b.ToTable("Users");
        });
        modelBuilder.Entity<ApplicationRole>(b =>
        {
            b.ToTable("Roles");
        });
        modelBuilder.Entity<IdentityUserRole<Guid>>(b =>
        {
            b.ToTable("UserRoles");
        });
        modelBuilder.Entity<IdentityUserClaim<Guid>>(b =>
        {
            b.ToTable("UserClaims");
        });
        modelBuilder.Entity<IdentityUserLogin<Guid>>(b =>
        {
            b.ToTable("UserLogins");
        });
        modelBuilder.Entity<IdentityRoleClaim<Guid>>(b =>
        {
            b.ToTable("RoleClaims");
        });
        modelBuilder.Entity<IdentityUserToken<Guid>>(b =>
        {
            b.ToTable("UserTokens");
        });
        modelBuilder.Entity<Property>()
            .HasMany(p => p.Contracts)
            .WithOne(c => c.Property)
            .HasForeignKey(c => c.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        // Add seed data for PropertyStatus
        modelBuilder.Entity<PropertyStatus>().HasData(
            new PropertyStatus { Id = 1, Name = "Available" },
            new PropertyStatus { Id = 2, Name = "Rented" },
            new PropertyStatus { Id = 3, Name = "Sold" });

        // Add seed data for ContractType
        modelBuilder.Entity<ContractType>().HasData(
            new ContractType { Id = 1, Name = "Rent" },
            new ContractType { Id = 2, Name = "Sale" });

        modelBuilder.Entity<Contract>()
            .HasOne(c => c.User) // Ensure Contract has a User reference
            .WithMany(u => u.Contracts) // Ensure User has many Contracts
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}