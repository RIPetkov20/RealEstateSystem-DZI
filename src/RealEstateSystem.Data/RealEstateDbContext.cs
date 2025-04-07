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
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<InquiryTypeEntity> InquiryTypes { get; set; }
    public DbSet<InquiryStatusEntity> InquiryStatuses { get; set; }
    public DbSet<PropertyInquiry> PropertyInquiries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PropertyImage>()
            .HasOne(p => p.Property)
            .WithMany(p => p.PropertyImages)
            .HasForeignKey(p => p.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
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

        modelBuilder.Entity<PropertyStatus>().HasData(
            new PropertyStatus { Id = 1, Name = "Свободен" },
            new PropertyStatus { Id = 2, Name = "Нает" },
            new PropertyStatus { Id = 3, Name = "Продаден" },
            new PropertyStatus { Id = 4, Name = "За продажба" },
            new PropertyStatus { Id = 5, Name = "За наемане" });

        modelBuilder.Entity<ContractType>().HasData(
            new ContractType { Id = 1, Name = "За наемане" },
            new ContractType { Id = 2, Name = "За продажба" });

        modelBuilder.Entity<Contract>()
            .HasOne(c => c.User)
            .WithMany(u => u.Contracts)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PropertyInquiry>()
            .HasOne(pi => pi.Property)
            .WithMany()
            .HasForeignKey(pi => pi.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PropertyInquiry>()
            .HasOne(pi => pi.Client)
            .WithMany()
            .HasForeignKey(pi => pi.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PaymentMethod>().HasData(
            new PaymentMethod { Id = 1, Name = "Банков превод" },
            new PaymentMethod { Id = 2, Name = "В брой" },
            new PaymentMethod { Id = 3, Name = "Чек" },
            new PaymentMethod { Id = 4, Name = "Кредитна карта" },
            new PaymentMethod { Id = 5, Name = "Директен дебит" });

        modelBuilder.Entity<InquiryTypeEntity>().HasData(
            new InquiryTypeEntity { Id = 1, Name = "Наемане" },
            new InquiryTypeEntity { Id = 2, Name = "Покупка" });

        modelBuilder.Entity<InquiryStatusEntity>().HasData(
            new InquiryStatusEntity { Id = 1, Name = "Ново" },
            new InquiryStatusEntity { Id = 2, Name = "Прочетено" },
            new InquiryStatusEntity { Id = 3, Name = "Установена връзка с клиента" },
            new InquiryStatusEntity { Id = 4, Name = "Затворено" });
    }
}