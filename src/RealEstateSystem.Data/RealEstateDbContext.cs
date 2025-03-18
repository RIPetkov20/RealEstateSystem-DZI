using System;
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
}