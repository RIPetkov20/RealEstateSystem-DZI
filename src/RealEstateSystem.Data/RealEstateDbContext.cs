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
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        // Configure Contract-User relationship
        modelBuilder.Entity<Contract>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}