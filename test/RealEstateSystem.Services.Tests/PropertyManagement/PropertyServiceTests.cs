using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Property.Internal;
using Xunit;

namespace RealEstateSystem.Services.Tests.PropertyManagement;

public class PropertyServiceTests
{
    private readonly Guid _testUserId = Guid.NewGuid();

    [Fact]
    public async Task GetAllPropertiesAsync_WithExistingProperties_ShouldReturnProperties()
    {
        // Arrange
        var dbContext = SetupDbContextWithTestData();
        var service = CreatePropertyService(dbContext);

        // Act
        var result = await service.GetAllPropertiesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.ElementAt(0).Name.Should().Be("Тестов имот 2");
        result.ElementAt(1).Name.Should().Be("Тестов имот 1");
    }

    [Fact]
    public async Task GetAllPropertiesAsync_WithNoProperties_ShouldReturnEmptyCollection()
    {
        // Arrange
        var dbContext = TestHelpers.CreateDbContext();
        var service = CreatePropertyService(dbContext);

        // Act
        var result = await service.GetAllPropertiesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPropertyByIdAsync_WithExistingProperty_ShouldReturnProperty()
    {
        // Arrange
        var dbContext = SetupDbContextWithTestData();
        var service = CreatePropertyService(dbContext);

        // Act
        var result = await service.GetPropertyByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Тестов имот 1");
        result.Space.Should().Be(100);
        result.Price.Should().Be(200000);
    }

    [Fact]
    public async Task GetPropertyByIdAsync_WithNonExistingProperty_ShouldReturnNull()
    {
        // Arrange
        var dbContext = SetupDbContextWithTestData();
        var service = CreatePropertyService(dbContext);

        // Act
        var result = await service.GetPropertyByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPropertyTypesAsync_ShouldReturnAllPropertyTypes()
    {
        // Arrange
        var dbContext = TestHelpers.CreateDbContext();
        dbContext.PropertyTypes.AddRange(
            new Data.PropertyType { Id = 1, Name = "Апартамент" },
            new Data.PropertyType { Id = 2, Name = "Къща" },
            new Data.PropertyType { Id = 3, Name = "Офис" }
        );
        await dbContext.SaveChangesAsync();

        var service = CreatePropertyService(dbContext);

        // Act
        var result = await service.GetPropertyTypesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Select(pt => pt.Name).Should().Contain(new[] { "Апартамент", "Къща", "Офис" });
    }

    [Fact]
    public async Task AddPropertyAsync_WithValidProperty_ShouldAddToDatabase()
    {
        // Arrange
        var dbContext = TestHelpers.CreateDbContext();
        var service = CreatePropertyService(dbContext);

        var propertyModel = new RealEstateSystem.Services.Property.Models.Property
        {
            Name = "Нов имот",
            Space = 150,
            ConstructionTypeId = 1,
            YearOfConstruction = 2020,
            DegreeOfCompletionId = 1,
            FloorId = 2,
            FloorNumber = 3,
            Yard = 0,
            AreaId = 1,
            Description = "Тестово описание",
            PropertyTypeId = 1,
            Location = "Тестово местоположение",
            LocationLat = 42.6977M,
            LocationLng = 23.3219M,
            Owner = "Тестов собственик",
            Price = 250000,
            IsForSale = true,
            IsForRent = false
        };

        // Act
        await service.AddPropertyAsync(propertyModel, null);

        // Assert
        var addedProperty = await dbContext.Properties.FirstOrDefaultAsync(p => p.Name == "Нов имот");
        addedProperty.Should().NotBeNull();
        addedProperty!.Name.Should().Be("Нов имот");
        addedProperty.Space.Should().Be(150);
        addedProperty.Price.Should().Be(250000);
        addedProperty.IsForSale.Should().BeTrue();
        addedProperty.IsForRent.Should().BeFalse();
        addedProperty.PropertyStatusId.Should().Be(4); // Status for "За продажба"
        addedProperty.UserId.Should().Be(_testUserId);
    }

    [Fact]
    public async Task UpdatePropertyAsync_WithExistingProperty_ShouldUpdateDatabase()
    {
        // Arrange
        var dbContext = SetupDbContextWithTestData();
        var service = CreatePropertyService(dbContext);

        var propertyToUpdate = new RealEstateSystem.Services.Property.Models.Property
        {
            Id = 1,
            Name = "Обновен имот",
            Space = 120,
            Price = 220000,
            IsForRent = true,
            IsForSale = false
        };

        // Act
        await service.UpdatePropertyAsync(propertyToUpdate, null, null);

        // Assert
        var updatedProperty = await dbContext.Properties.FindAsync(1);
        updatedProperty.Should().NotBeNull();
        updatedProperty!.Name.Should().Be("Обновен имот");
        updatedProperty.Space.Should().Be(120);
        updatedProperty.Price.Should().Be(220000);
        updatedProperty.IsForRent.Should().BeTrue();
        updatedProperty.IsForSale.Should().BeFalse();
        updatedProperty.PropertyStatusId.Should().Be(5); // Status for "Под наем"
    }

    [Fact]
    public async Task DeletePropertyAsync_WithExistingProperty_ShouldRemoveFromDatabase()
    {
        // Arrange
        var dbContext = SetupDbContextWithTestData();
        var service = CreatePropertyService(dbContext);

        // Act
        var result = await service.DeletePropertyAsync(1);

        // Assert
        result.Succeeded.Should().BeTrue();
        var deletedProperty = await dbContext.Properties.FindAsync(1);
        deletedProperty.Should().BeNull();
    }

    [Fact]
    public async Task DeletePropertyAsync_WithNonExistingProperty_ShouldReturnUnsuccessful()
    {
        // Arrange
        var dbContext = TestHelpers.CreateDbContext();
        var service = CreatePropertyService(dbContext);

        // Act
        var result = await service.DeletePropertyAsync(999);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Message.Should().Be("Error during deleting property");
    }

    [Fact]
    public async Task GetAllForDropdownAsync_ShouldReturnPropertiesForDropdown()
    {
        // Arrange
        var dbContext = SetupDbContextWithTestData();
        var service = CreatePropertyService(dbContext);

        // Act
        var result = await service.GetAllForDropdownAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Select(p => p.Name).Should().Contain(new[] { "Тестов имот 1", "Тестов имот 2" });
    }

    private RealEstateDbContext SetupDbContextWithTestData()
    {
        var dbContext = TestHelpers.CreateDbContext();

        var propertyType = new Data.PropertyType { Id = 1, Name = "Апартамент" };
        var constructionType = new Data.ConstructionType { Id = 1, Name = "Тухла" };
        var degreeOfCompletion = new Data.DegreeOfCompletion { Id = 1, Name = "Завършен" };
        var floor = new Data.Floor { Id = 1, Name = "Първи етаж" };
        var area = new Data.Area { Id = 1, Name = "Център" };
        var propertyStatus = new Data.PropertyStatus { Id = 1, Name = "Активен" };

        dbContext.PropertyTypes.Add(propertyType);
        dbContext.ConstructionTypes.Add(constructionType);
        dbContext.DegreesOfCompletion.Add(degreeOfCompletion);
        dbContext.Floors.Add(floor);
        dbContext.Areas.Add(area);
        dbContext.PropertyStatuses.Add(propertyStatus);
        dbContext.PropertyStatuses.Add(new Data.PropertyStatus { Id = 4, Name = "За продажба" });
        dbContext.PropertyStatuses.Add(new Data.PropertyStatus { Id = 5, Name = "Под наем" });

        dbContext.Properties.AddRange(
            new Data.Property
            {
                Id = 1,
                UserId = _testUserId,
                Name = "Тестов имот 1",
                Space = 100,
                ConstructionTypeId = 1,
                YearOfConstruction = 2010,
                DegreeOfCompletionId = 1,
                FloorId = 1,
                FloorNumber = 2,
                Yard = 0,
                AreaId = 1,
                Description = "Описание 1",
                PropertyTypeId = 1,
                Location = "Местоположение 1",
                LocationLat = 42.6977M,
                LocationLng = 23.3219M,
                Owner = "Собственик 1",
                Price = 200000,
                IsForSale = true,
                IsForRent = false,
                PropertyStatusId = 1,
                PropertyImages = new List<Data.PropertyImage>
                {
                    new Data.PropertyImage
                    {
                        Id = 1,
                        PropertyId = 1,
                        ImagePath = "тестово_изображение1.jpg"
                    }
                }
            },
            new Data.Property
            {
                Id = 2,
                UserId = _testUserId,
                Name = "Тестов имот 2",
                Space = 150,
                ConstructionTypeId = 1,
                YearOfConstruction = 2015,
                DegreeOfCompletionId = 1,
                FloorId = 1,
                FloorNumber = 1,
                Yard = 50,
                AreaId = 1,
                Description = "Описание 2",
                PropertyTypeId = 1,
                Location = "Местоположение 2",
                LocationLat = 42.6977M,
                LocationLng = 23.3219M,
                Owner = "Собственик 2",
                Price = 300000,
                IsForSale = true,
                IsForRent = false,
                PropertyStatusId = 1
            }
        );

        dbContext.SaveChanges();
        return dbContext;
    }

    private PropertyService CreatePropertyService(RealEstateDbContext dbContext)
    {
        var mockHttpContext = new Mock<HttpContext>();
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
            new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, _testUserId.ToString())
            }));

        mockHttpContext.Setup(m => m.User).Returns(claimsPrincipal);

        var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        mockHttpContextAccessor.Setup(m => m.HttpContext).Returns(mockHttpContext.Object);

        var mockEnvironment = new Mock<IWebHostEnvironment>();
        mockEnvironment.Setup(m => m.WebRootPath).Returns("webroot");

        return new PropertyService(
            dbContext,
            mockEnvironment.Object,
            mockHttpContextAccessor.Object);
    }
}