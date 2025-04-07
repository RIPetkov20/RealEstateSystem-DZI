using System;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using RealEstateSystem.Data;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RealEstateSystem.Presentation.Tests;

public static class TestDataSeeder
{
    public static void SeedTestData(RealEstateDbContext context)
    {
        // Ensure we have fresh data for each test
        CleanDatabase(context);

        // Add seed data for tests
        SeedUsers(context);
        
        // First seed reference data without explicit IDs
        SeedReferenceData(context);
        
        // Then seed properties that depend on the reference data
        SeedProperties(context);
        
        context.SaveChanges();
    }

    private static void CleanDatabase(RealEstateDbContext context)
    {
        // Clear tables to avoid conflicts
        context.Contracts.RemoveRange(context.Contracts.ToList());
        context.LandlordOrSellers.RemoveRange(context.LandlordOrSellers.ToList());
        context.Clients.RemoveRange(context.Clients.ToList());
        context.Properties.RemoveRange(context.Properties.ToList());
        context.SaveChanges();
    }

    private static void SeedUsers(RealEstateDbContext context)
    {
        if (!context.Users.Any())
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            
            var user = new ApplicationUser
            {
                Id = Guid.Parse("7C01B312-4CF9-4DA1-A078-1666ABD45932"),
                UserName = "test@example.com",
                NormalizedUserName = "TEST@EXAMPLE.COM",
                Email = "test@example.com",
                NormalizedEmail = "TEST@EXAMPLE.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                //Name = "Тест Тестов",
                PhoneNumber = "0888123456"
            };
            
            user.PasswordHash = hasher.HashPassword(user, "Test@123");
            
            context.Users.Add(user);
            context.SaveChanges();
        }
    }
    
    private static void SeedReferenceData(RealEstateDbContext context)
    {
        // Instead of setting explicit IDs, we'll let the database assign them
        
        // Seed property types
        if (!context.PropertyTypes.Any())
        {
            var propertyTypes = new List<PropertyType>
            {
                new PropertyType { Name = "Апартамент" },
                new PropertyType { Name = "Къща" },
                new PropertyType { Name = "Вила" },
                new PropertyType { Name = "Парцел" },
                new PropertyType { Name = "Офис" },
                new PropertyType { Name = "Магазин" },
                new PropertyType { Name = "Склад" }
            };
            
            context.PropertyTypes.AddRange(propertyTypes);
            context.SaveChanges();
        }
        
        // Seed areas
        if (!context.Areas.Any())
        {
            var areas = new List<Area>
            {
                new Area { Name = "Център" },
                new Area { Name = "Изток" },
                new Area { Name = "Запад" },
                new Area { Name = "Север" },
                new Area { Name = "Юг" },
                new Area { Name = "Лозенец" },
                new Area { Name = "Младост" }
            };
            
            context.Areas.AddRange(areas);
            context.SaveChanges();
        }
        
        // Seed construction types
        if (!context.ConstructionTypes.Any())
        {
            var constructionTypes = new List<ConstructionType>
            {
                new ConstructionType { Name = "Панел" },
                new ConstructionType { Name = "ЕПК" },
                new ConstructionType { Name = "Тухла" },
                new ConstructionType { Name = "Гредоред" },
                new ConstructionType { Name = "Монолитен" }
            };
            
            context.ConstructionTypes.AddRange(constructionTypes);
            context.SaveChanges();
        }
        
        // Seed floors
        if (!context.Floors.Any())
        {
            var floors = new List<Floor>
            {
                new Floor { Name = "Партер" },
                new Floor { Name = "1-ви етаж" },
                new Floor { Name = "2-ри етаж" },
                new Floor { Name = "3-ти етаж" },
                new Floor { Name = "Последен етаж" },
                new Floor { Name = "Мансарден етаж" }
            };
            
            context.Floors.AddRange(floors);
            context.SaveChanges();
        }
        
        // Seed degrees of completion
        if (!context.DegreesOfCompletion.Any())
        {
            var degreesOfCompletion = new List<DegreeOfCompletion>
            {
                new DegreeOfCompletion { Name = "Завършен (Акт 16)" },
                new DegreeOfCompletion { Name = "Груб строеж" },
                new DegreeOfCompletion { Name = "В строеж" },
                new DegreeOfCompletion { Name = "Проект" }
            };
            
            context.DegreesOfCompletion.AddRange(degreesOfCompletion);
            context.SaveChanges();
        }
        
        // Ensure property statuses are seeded
        if (!context.PropertyStatuses.Any())
        {
            var statuses = new List<PropertyStatus>
            {
                new PropertyStatus { Name = "Свободен" },
                new PropertyStatus { Name = "Нает" },
                new PropertyStatus { Name = "Продаден" },
                new PropertyStatus { Name = "За продажба" },
                new PropertyStatus { Name = "За наемане" }
            };
            
            context.PropertyStatuses.AddRange(statuses);
            context.SaveChanges();
        }
        
        // Ensure contract types are seeded
        if (!context.ContractTypes.Any())
        {
            var types = new List<ContractType>
            {
                new ContractType { Name = "За наемане" },
                new ContractType { Name = "За продажба" }
            };
            
            context.ContractTypes.AddRange(types);
            context.SaveChanges();
        }
        
        // Ensure payment methods are seeded
        if (!context.PaymentMethods.Any())
        {
            var methods = new List<PaymentMethod>
            {
                new PaymentMethod { Name = "Банков превод" },
                new PaymentMethod { Name = "В брой" },
                new PaymentMethod { Name = "Чек" },
                new PaymentMethod { Name = "Кредитна карта" },
                new PaymentMethod { Name = "Директен дебит" }
            };
            
            context.PaymentMethods.AddRange(methods);
            context.SaveChanges();
        }
    }

    private static void SeedProperties(RealEstateDbContext context)
    {
        if (!context.Properties.Any())
        {
            var userId = context.Users.First().Id;
            
            // Look up reference data by name since IDs are auto-assigned
            var tuhla = context.ConstructionTypes.First(ct => ct.Name == "Тухла");
            var monoliten = context.ConstructionTypes.First(ct => ct.Name == "Монолитен");
            var mladost = context.Areas.First(a => a.Name == "Младост");
            var lozenets = context.Areas.First(a => a.Name == "Лозенец");
            var apartment = context.PropertyTypes.First(pt => pt.Name == "Апартамент");
            var house = context.PropertyTypes.First(pt => pt.Name == "Къща");
            var finishedConstruction = context.DegreesOfCompletion.First(dc => dc.Name == "Завършен (Акт 16)");
            var secondFloor = context.Floors.First(f => f.Name == "2-ри етаж");
            var firstFloor = context.Floors.First(f => f.Name == "1-ви етаж");
            var available = context.PropertyStatuses.First(ps => ps.Name == "Свободен");
            
            var properties = new List<Property>
            {
                new Property
                {
                    Name = "Двустаен апартамент в Младост",
                    Space = 65.5m,
                    ConstructionTypeId = tuhla.Id,
                    YearOfConstruction = 2015,
                    DegreeOfCompletionId = finishedConstruction.Id,
                    FloorId = secondFloor.Id,
                    FloorNumber = 2,
                    Description = "Просторен двустаен апартамент с прекрасна гледка към парка. Състои се от хол, спалня, кухня, баня и тоалетна, и коридор.",
                    AreaId = mladost.Id,
                    PropertyTypeId = apartment.Id,
                    Location = "гр. София, кв. Младост 1, бл. 42А",
                    LocationLat = 42.635603m,
                    LocationLng = 23.384523m,
                    Owner = "Иван Петров",
                    Price = 150000m,
                    IsForRent = true,
                    IsForSale = true,
                    Furnished = true,
                    Unfurnished = false,
                    SeaPanorama = false,
                    MountainPanorama = true,
                    GarageOrParkingSpace = true,
                    AfterRepair = true,
                    ForRepair = false,
                    InAClosedComplex = true,
                    Gasified = true,
                    UserId = userId,
                    PropertyStatusId = available.Id
                },
                new Property
                {
                    Name = "Триетажна къща в Лозенец",
                    Space = 220m,
                    ConstructionTypeId = monoliten.Id,
                    YearOfConstruction = 2010,
                    DegreeOfCompletionId = finishedConstruction.Id,
                    FloorId = firstFloor.Id,
                    Yard = 350m,
                    Description = "Луксозна триетажна къща с двор, барбекю и гараж за две коли. Къщата разполага с три спални, хол, трапезария, кухня и три бани.",
                    AreaId = lozenets.Id,
                    PropertyTypeId = house.Id,
                    Location = "гр. София, кв. Лозенец, ул. Кръстьо Сарафов 15",
                    LocationLat = 42.675603m,
                    LocationLng = 23.324523m,
                    Owner = "Мария Иванова",
                    Price = 450000m,
                    IsForRent = false,
                    IsForSale = true,
                    Furnished = false,
                    Unfurnished = true,
                    SeaPanorama = false,
                    MountainPanorama = true,
                    GarageOrParkingSpace = true,
                    AfterRepair = false,
                    ForRepair = false,
                    InAClosedComplex = true,
                    Gasified = true,
                    UserId = userId,
                    PropertyStatusId = available.Id
                }
            };
            
            context.Properties.AddRange(properties);
            context.SaveChanges();
        }
    }
}