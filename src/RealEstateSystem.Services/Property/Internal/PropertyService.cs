using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Essentials.Results;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Property.Contract;
using RealEstateSystem.Services.Property.Models;

namespace RealEstateSystem.Services.Property.Internal;

internal class PropertyService : IPropertyService
{
    private readonly RealEstateDbContext context;

    public PropertyService(RealEstateDbContext context)
    {
        this.context = context;
    }

    public async Task<IEnumerable<Models.Property>> GetAllPropertiesAsync()
    {
        var properties = await this.context.Properties
            .Include(p => p.Area) // Include Area navigation property
            .Include(p => p.PropertyType)
            .Include(p => p.ConstructionType)
            .Include(p => p.DegreeOfCompletion)
            .Include(p => p.Floor)
            .Include(p => p.Images)
            .ToListAsync();
        return properties.Select(p => new Models.Property
        {
            Id = p.Id,
            Name = p.Name,
            Space = p.Space,
            ConstructionTypeId = p.PropertyTypeId,
            ConstructionTypeName = p.ConstructionType?.Name,
            YearOfConstruction = p.YearOfConstruction,
            DegreeOfCompletionId = p.DegreeOfCompletionId,
            DegreeOfCompletionName = p.DegreeOfCompletion?.Name,
            FloorId = p.FloorId,
            FloorName = p.Floor?.Name,
            FloorNumber = p.FloorNumber,
            Yard = p.Yard,
            AreaId = p.AreaId,
            AreaName = p.Area?.Name,
            Description = p.Description,
            PropertyTypeId = p.PropertyTypeId,
            PropertyTypeName = p.PropertyType?.Name,
            Location = p.Location,
            LocationLat = p.LocationLat,
            LocationLng = p.LocationLng,
            Owner = p.Owner,
            Price = p.Price!.Value,
            IsForRent = p.IsForRent,
            IsForSale = p.IsForSale,
            Furnished = p.Furnished,
            Unfurnished = p.Unfurnished,
            SeaPanorama = p.SeaPanorama,
            MountainPanorama = p.MountainPanorama,
            GarageOrParkingSpace = p.GarageOrParkingSpace,
            AfterRepair = p.AfterRepair,
            ForRepair = p.ForRepair,
            InAClosedComplex = p.InAClosedComplex,
            Gasified = p.Gasified,
            Images = p.Images.Select(i => new Models.PropertyImage // Explicitly specify Models.PropertyImage
            {
                Id = i.Id,
                ImagePath = i.ImagePath,
                IsPrimary = i.IsPrimary,
                DisplayOrder = i.DisplayOrder,
            }).ToList(),
        });
    }

    public async Task<Models.Property?> GetPropertyByIdAsync(int id)
    {
        var property = await this.context.Properties
            .Include(p => p.Area)
            .Include(p => p.PropertyType) // Include Area entity
            .Include(p => p.ConstructionType)
            .Include(p => p.DegreeOfCompletion)
            .Include(p => p.Floor)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (property == null)
        {
            return null;
        }

        return new Models.Property
        {
            Id = property.Id,
            Name = property.Name,
            Space = property.Space,
            ConstructionTypeId = property.PropertyTypeId,
            ConstructionTypeName = property.ConstructionType != null ? property.ConstructionType.Name : null,
            YearOfConstruction = property.YearOfConstruction,
            DegreeOfCompletionId = property.DegreeOfCompletionId,
            DegreeOfCompletionName = property.DegreeOfCompletion != null ? property.DegreeOfCompletion.Name : null,
            FloorId = property.FloorId,
            FloorName = property.Floor != null ? property.Floor.Name : null,
            FloorNumber = property.FloorNumber,
            Yard = property.Yard,
            AreaId = property.AreaId,
            AreaName = property.Area != null ? property.Area.Name : null,
            Description = property.Description,
            PropertyTypeId = property.PropertyTypeId,
            PropertyTypeName = property.PropertyType != null ? property.PropertyType.Name : null,
            Location = property.Location,
            LocationLat = property.LocationLat,
            LocationLng = property.LocationLng,
            Owner = property.Owner,
            Price = property.Price!.Value,
            IsForRent = property.IsForRent,
            IsForSale = property.IsForSale,
            Furnished = property.Furnished,
            Unfurnished = property.Unfurnished,
            SeaPanorama = property.SeaPanorama,
            MountainPanorama = property.MountainPanorama,
            GarageOrParkingSpace = property.GarageOrParkingSpace,
            AfterRepair = property.AfterRepair,
            ForRepair = property.ForRepair,
            InAClosedComplex = property.InAClosedComplex,
            Gasified = property.Gasified,
            Images = property.Images.Select(i => new Models.PropertyImage // Explicit type
            {
                Id = i.Id,
                ImagePath = i.ImagePath,
                IsPrimary = i.IsPrimary,
                DisplayOrder = i.DisplayOrder,
            }).ToList(),
            // Default to empty list,
        };
    }

    public async Task<IEnumerable<Models.PropertyImage>> GetPropertyImagesAsync(int propertyId)
    {
        return await this.context.PropertyImages
            .Where(pi => pi.PropertyId == propertyId)
            .OrderBy(pi => pi.DisplayOrder)
            .Select(pi => new Models.PropertyImage
            {
                Id = pi.Id,
                ImagePath = pi.ImagePath,
                IsPrimary = pi.IsPrimary,
                DisplayOrder = pi.DisplayOrder,
            })
            .ToListAsync();
    }

    public async Task<List<Area>> GetPropertyAreasAsync()
    {
        return await this.context.Areas.ToListAsync();
    }

    public async Task<List<PropertyType>> GetPropertyTypesAsync()
    {
        return await this.context.PropertyTypes.ToListAsync();
    }

    public async Task<List<ConstructionType>> GetConstructionTypesAsync()
    {
        return await this.context.ConstructionTypes.ToListAsync();
    }

    public async Task<List<DegreeOfCompletion>> GetDegreesOfCompletionAsync()
    {
        return await this.context.DegreesOfCompletion.ToListAsync();
    }

    public async Task<List<Floor>> GetFloorsAsync()
    {
        return await this.context.Floors.ToListAsync();
    }

    public async Task AddPropertyAsync(Models.Property propertyModel)
    {
        var property = new Data.Property
        {
            Name = propertyModel.Name,
            Space = propertyModel.Space,
            ConstructionTypeId = propertyModel.ConstructionTypeId,
            YearOfConstruction = propertyModel.YearOfConstruction,
            DegreeOfCompletionId = propertyModel.DegreeOfCompletionId,
            FloorId = propertyModel.FloorId,
            FloorNumber = propertyModel.FloorNumber,
            Yard = propertyModel.Yard,
            AreaId = propertyModel.AreaId,
            Description = propertyModel.Description,
            PropertyTypeId = propertyModel.PropertyTypeId,
            Location = propertyModel.Location,
            LocationLat = propertyModel.LocationLat,
            LocationLng = propertyModel.LocationLng,
            Owner = propertyModel.Owner,
            Price = propertyModel.Price!.Value,
            IsForRent = propertyModel.IsForRent,
            IsForSale = propertyModel.IsForSale,
            Furnished = propertyModel.Furnished,
            Unfurnished = propertyModel.Unfurnished,
            SeaPanorama = propertyModel.SeaPanorama,
            MountainPanorama = propertyModel.MountainPanorama,
            GarageOrParkingSpace = propertyModel.GarageOrParkingSpace,
            AfterRepair = propertyModel.AfterRepair,
            ForRepair = propertyModel.ForRepair,
            InAClosedComplex = propertyModel.InAClosedComplex,
            Gasified = propertyModel.Gasified,
            Images = propertyModel.Images.Select(i => new Data.PropertyImage
            {
                ImagePath = i.ImagePath,
                IsPrimary = i.IsPrimary,
                DisplayOrder = i.DisplayOrder,
            }).ToList(),
        };

        await this.context.Properties.AddAsync(property);
        await this.context.SaveChangesAsync();
    }

    public async Task UpdatePropertyAsync(Models.Property propertyModel)
    {
        var property = await this.context.Properties
            .Include(p => p.Images) // Include images for modification
            .FirstOrDefaultAsync(p => p.Id == propertyModel.Id);
        if (property == null)
        {
            return;
        }

        property.Name = propertyModel.Name;
        property.Space = propertyModel.Space;
        property.ConstructionTypeId = propertyModel.ConstructionTypeId;
        property.YearOfConstruction = propertyModel.YearOfConstruction;
        property.DegreeOfCompletionId = propertyModel.DegreeOfCompletionId;
        property.FloorId = propertyModel.FloorId;
        property.FloorNumber = propertyModel.FloorNumber;
        property.Yard = propertyModel.Yard;
        property.Description = propertyModel.Description;
        property.PropertyTypeId = propertyModel.PropertyTypeId;
        property.Location = propertyModel.Location;
        property.LocationLat = propertyModel.LocationLat;
        property.LocationLng = propertyModel.LocationLng;
        property.Owner = propertyModel.Owner;
        property.Price = propertyModel.Price;
        property.IsForRent = propertyModel.IsForRent;
        property.IsForSale = propertyModel.IsForSale;
        property.Furnished = propertyModel.Furnished;
        property.Unfurnished = propertyModel.Unfurnished;
        property.SeaPanorama = propertyModel.SeaPanorama;
        property.MountainPanorama = propertyModel.MountainPanorama;
        property.GarageOrParkingSpace = propertyModel.GarageOrParkingSpace;
        property.AfterRepair = propertyModel.AfterRepair;
        property.ForRepair = propertyModel.ForRepair;
        property.InAClosedComplex = propertyModel.InAClosedComplex;
        property.Gasified = propertyModel.Gasified;

        this.UpdatePropertyImages(property, propertyModel.Images);

        this.context.Properties.Update(property);
        await this.context.SaveChangesAsync();
    }

    public async Task<StandardResult> DeletePropertyAsync(int id)
    {
        var property = await this.context.Properties.FindAsync(id);
        if (property != null)
        {
            this.context.Properties.Remove(property);
            await this.context.SaveChangesAsync();
            return StandardResult.SuccessfulResult();
        }

        return StandardResult.UnsuccessfulResult("Error during deleting course");
    }

    private void UpdatePropertyImages(Data.Property property, List<Services.Property.Models.PropertyImage> imageModels)
    {
        // Remove deleted images
        var imagesToRemove = property.Images
            .Where(existing => !imageModels.Any(m => m.Id == existing.Id))
            .ToList();

        foreach (var img in imagesToRemove)
        {
            property.Images.Remove(img);
            // Optional: Delete physical file
            // await DeleteImageFileAsync(img.ImagePath);
        }

        // Update existing or add new images
        foreach (var model in imageModels)
        {
            if (model.Id == 0)
            {
                property.Images.Add(new Data.PropertyImage
                {
                    ImagePath = model.ImagePath,
                    IsPrimary = model.IsPrimary,
                    DisplayOrder = model.DisplayOrder,
                    PropertyId = property.Id,
                });
            }
            else
            {
                var existing = property.Images.FirstOrDefault(i => i.Id == model.Id);
                if (existing != null)
                {
                    existing.IsPrimary = model.IsPrimary;
                    existing.DisplayOrder = model.DisplayOrder;
                }
            }
        }
    }
}