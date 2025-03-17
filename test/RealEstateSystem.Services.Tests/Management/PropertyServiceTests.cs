/*using System;
using System.Threading.Tasks;
using Essentials.Results;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Property.Contract;
using RealEstateSystem.Services.Property.Internal;
using RealEstateSystem.Services.Property.Models;
using RealEstateSystem.Services.Tests;
using Xunit;
using Property = RealEstateSystem.Services.Property.Models.Property;

namespace RealEstateSystem.Services.Tests.Management;

 public class PropertyServiceTests
    {
        [Fact]
        public async Task GetAllPropertiesAsync_ShouldReturnAllProperties()
        {
            // Arrange
            var dbContext = TestHelpers.CreateDbContext();
            dbContext.Properties.Add(new Data.Property
            {
                Id = 1,
                Name = "Property 1",
                Description = "Description 1",
                Type = "Type 1",
                Location = "Location 1",
                Owner = "Owner 1",
                Price = 100000,
                IsForRent = true,
                IsForSale = false
            });
            await dbContext.SaveChangesAsync();

            var propertyService = new PropertyService(dbContext);

            // Act
            var properties = await propertyService.GetAllPropertiesAsync();

            // Assert
            properties.Should().NotBeNull();
            properties.Should().HaveCount(1);
            properties.Should().Contain(p => p.Name == "Property 1");
        }

        [Fact]
        public async Task GetPropertyByIdAsync_OnExistingProperty_ShouldReturnProperty()
        {
            // Arrange
            var dbContext = TestHelpers.CreateDbContext();
            dbContext.Properties.Add(new Data.Property
            {
                Id = 1,
                Name = "Property 1",
                Description = "Description 1",
                Type = "Type 1",
                Location = "Location 1",
                Owner = "Owner 1",
                Price = 100000,
                IsForRent = true,
                IsForSale = false
            });
            await dbContext.SaveChangesAsync();

            var propertyService = new PropertyService(dbContext);

            // Act
            var property = await propertyService.GetPropertyByIdAsync(1);

            // Assert
            property.Should().NotBeNull();
            property.Id.Should().Be(1);
            property.Name.Should().Be("Property 1");
            property.Description.Should().Be("Description 1");
        }

        [Fact]
        public async Task GetPropertyByIdAsync_OnNonExistingProperty_ShouldReturnNull()
        {
            // Arrange
            var dbContext = TestHelpers.CreateDbContext();
            var propertyService = new PropertyService(dbContext);

            // Act
            var property = await propertyService.GetPropertyByIdAsync(1);

            // Assert
            property.Should().BeNull();
        }

        [Fact]
        public async Task AddPropertyAsync_ShouldAddProperty()
        {
            // Arrange
            var dbContext = TestHelpers.CreateDbContext();
            var propertyService = new PropertyService(dbContext);

            var propertyModel = new Property.Models.Property
            {
                Name = "New Property",
                Description = "New Description",
                Type = "New Type",
                Location = "New Location",
                Owner = "New Owner",
                Price = 200000,
                IsForRent = false,
                IsForSale = true
            };

            // Act
            await propertyService.AddPropertyAsync(propertyModel);

            // Assert
            var property = await dbContext.Properties.FirstOrDefaultAsync();
            property.Should().NotBeNull();
            property.Name.Should().Be("New Property");
            property.Description.Should().Be("New Description");
        }

        /*[Fact]
        public async Task UpdatePropertyAsync_OnExistingProperty_ShouldUpdateProperty()
        {
            // Arrange
            var dbContext = TestHelpers.CreateDbContext();
            dbContext.Properties.Add(new Data.Property
            {
                Id = 1,
                Name = "Property 1",
                Description = "Description 1",
                Type = "Type 1",
                Location = "Location 1",
                Owner = "Owner 1",
                Price = 100000,
                IsForRent = true,
                IsForSale = false
            });
            await dbContext.SaveChangesAsync();

            var propertyService = new PropertyService(dbContext);

            var updatedPropertyModel = new Data.Property
            {
                Id = 1,
                Name = "Updated Property",
                Description = "Updated Description",
                Type = "Updated Type",
                Location = "Updated Location",
                Owner = "Updated Owner",
                Price = 150000,
                IsForRent = false,
                IsForSale = true
            };

            // Act
            await propertyService.UpdatePropertyAsync(updatedPropertyModel);

            // Assert
            var property = await dbContext.Properties.FindAsync(1);
            property.Should().NotBeNull();
            property.Name.Should().Be("Updated Property");
            property.Description.Should().Be("Updated Description");
            property.Price.Should().Be(150000);
        }#1#

        [Fact]
        public async Task DeletePropertyAsync_OnExistingProperty_ShouldDeleteProperty()
        {
            // Arrange
            var dbContext = TestHelpers.CreateDbContext();
            dbContext.Properties.Add(new Data.Property
            {
                Id = 1,
                Name = "Property 1",
                Description = "Description 1",
                Type = "Type 1",
                Location = "Location 1",
                Owner = "Owner 1",
                Price = 100000,
                IsForRent = true,
                IsForSale = false
            });
            await dbContext.SaveChangesAsync();

            var propertyService = new PropertyService(dbContext);

            // Act
            var result = await propertyService.DeletePropertyAsync(1);

            // Assert
            result.Should().NotBeNull();
            result.Succeeded.Should().BeTrue();

            var property = await dbContext.Properties.FindAsync(1);
            property.Should().BeNull();
        }

        [Fact]
        public async Task DeletePropertyAsync_OnNonExistingProperty_ShouldReturnFailure()
        {
            // Arrange
            var dbContext = TestHelpers.CreateDbContext();
            var propertyService = new PropertyService(dbContext);

            // Act
            var result = await propertyService.DeletePropertyAsync(1);

            // Assert
            result.Should().NotBeNull();
            result.Succeeded.Should().BeFalse();
            result.Message.Should().Be("Error during deleting course");
        }
    }*/