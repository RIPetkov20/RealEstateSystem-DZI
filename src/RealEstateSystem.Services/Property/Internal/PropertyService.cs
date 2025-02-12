using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Services.DTOs;
using RealEstateSystem.Services.Property.Contract;

namespace RealEstateSystem.Services.Property.Internal;

public class PropertyService : IPropertyService
    {
        private readonly RealEstateDbContext context;

        public PropertyService(RealEstateDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<PropertyDTO>> GetAllPropertiesAsync()
        {
            var properties = await this.context.Properties.ToListAsync();
            return properties.Select(p => new PropertyDTO
            {
                Id = p.Id,
                Name = p.Name,
                Address = p.Address,
                Owner = p.Owner,
                RentAmount = p.RentAmount,
            });
        }

        public async Task<PropertyDTO?> GetPropertyByIdAsync(int id)
        {
            var property = await this.context.Properties.FindAsync(id);
            if (property == null)
            {
                return null;
            }

            return new PropertyDTO
            {
                Id = property.Id,
                Name = property.Name,
                Address = property.Address,
                Owner = property.Owner,
                RentAmount = property.RentAmount,
            };
        }

        public async Task AddPropertyAsync(PropertyDTO propertyDTO)
        {
            var property = new Data.Property
            {
                Name = propertyDTO.Name,
                Address = propertyDTO.Address,
                Owner = propertyDTO.Owner,
                RentAmount = propertyDTO.RentAmount,
            };

            await this.context.Properties.AddAsync(property);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdatePropertyAsync(PropertyDTO propertyDTO)
        {
            var property = await this.context.Properties.FindAsync(propertyDTO.Id);
            if (property == null)
            {
                return;
            }

            property.Name = propertyDTO.Name;
            property.Address = propertyDTO.Address;
            property.Owner = propertyDTO.Owner;
            property.RentAmount = propertyDTO.RentAmount;

            this.context.Properties.Update(property);
            await this.context.SaveChangesAsync();
        }

        public async Task DeletePropertyAsync(int id)
        {
            var property = await this.context.Properties.FindAsync(id);
            if (property != null)
            {
                this.context.Properties.Remove(property);
                await this.context.SaveChangesAsync();
            }
        }
    }