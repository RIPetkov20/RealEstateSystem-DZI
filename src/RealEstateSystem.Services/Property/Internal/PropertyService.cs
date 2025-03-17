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

public class PropertyService : IPropertyService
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
                .ToListAsync();
            return properties.Select(p => new Models.Property
            {
                Id = p.Id,
                Name = p.Name,
                AreaId = p.AreaId,
                AreaName = p.Area?.Name,
                Description = p.Description,
                PropertyTypeId = p.PropertyTypeId,
                PropertyTypeName = p.PropertyType?.Name,
                Location = p.Location,
                Owner = p.Owner,
                Price = p.Price!.Value,
                IsForRent = p.IsForRent,
                IsForSale = p.IsForSale,
            });
        }

        public async Task<Models.Property?> GetPropertyByIdAsync(int id)
        {
            var property = await this.context.Properties
                .Include(p => p.Area)
                .Include(p => p.PropertyType) // Include Area entity
                .FirstOrDefaultAsync(p => p.Id == id);
            if (property == null)
            {
                return null;
            }

            return new Models.Property
            {
                Id = property.Id,
                Name = property.Name,
                AreaId = property.AreaId,
                AreaName = property.Area != null ? property.Area.Name : null,
                Description = property.Description,
                PropertyTypeId = property.PropertyTypeId,
                PropertyTypeName = property.PropertyType != null ? property.PropertyType.Name : null,
                Location = property.Location,
                Owner = property.Owner,
                Price = property.Price!.Value,
                IsForRent = property.IsForRent,
                IsForSale = property.IsForSale,
            };
        }

        public async Task<List<Area>> GetPropertyAreasAsync()
        {
            return await this.context.Areas.ToListAsync();
        }

        public async Task<List<PropertyType>> GetPropertyTypesAsync()
        {
            return await this.context.PropertyTypes.ToListAsync();
        }

        public async Task AddPropertyAsync(Models.Property propertyModel)
        {
            var property = new Data.Property
            {
                Name = propertyModel.Name,
                AreaId = propertyModel.AreaId,
                Description = propertyModel.Description,
                PropertyTypeId = propertyModel.PropertyTypeId,
                Location = propertyModel.Location,
                Owner = propertyModel.Owner,
                Price = propertyModel.Price!.Value,
                IsForRent = propertyModel.IsForRent,
                IsForSale = propertyModel.IsForSale,
            };

            await this.context.Properties.AddAsync(property);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdatePropertyAsync(Models.Property propertyModel)
        {
            var property = await this.context.Properties.FindAsync(propertyModel.Id);
            if (property == null)
            {
                return;
            }

            property.Name = propertyModel.Name;
            property.Description = propertyModel.Description;
            property.PropertyTypeId = propertyModel.PropertyTypeId;
            property.Location = propertyModel.Location;
            property.Owner = propertyModel.Owner;
            property.Price = propertyModel.Price;
            property.IsForRent = propertyModel.IsForRent;
            property.IsForSale = propertyModel.IsForSale;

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
    }