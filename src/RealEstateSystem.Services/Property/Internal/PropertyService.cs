using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Essentials.Results;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Property.Contract;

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
            var properties = await this.context.Properties.ToListAsync();
            return properties.Select(p => new Models.Property
            {
                Id = p.Id,
                Name = p.Name,
                Address = p.Address,
                Owner = p.Owner,
                RentAmount = p.RentAmount!.Value,
            });
        }

        public async Task<Models.Property?> GetPropertyByIdAsync(int id)
        {
            var property = await this.context.Properties.FindAsync(id);
            if (property == null)
            {
                return null;
            }

            return new Models.Property
            {
                Id = property.Id,
                Name = property.Name,
                Address = property.Address,
                Owner = property.Owner,
                RentAmount = property.RentAmount!.Value,
            };
        }

        public async Task AddPropertyAsync(Models.Property propertyModel)
        {
            var property = new Data.Property
            {
                Name = propertyModel.Name,
                Address = propertyModel.Address,
                Owner = propertyModel.Owner,
                RentAmount = propertyModel.RentAmount,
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
            property.Address = propertyModel.Address;
            property.Owner = propertyModel.Owner;
            property.RentAmount = propertyModel.RentAmount;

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