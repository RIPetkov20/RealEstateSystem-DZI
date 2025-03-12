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
                Area = p.Area,
                Description = p.Description,
                Type = p.Type,
                Location = p.Location,
                Owner = p.Owner,
                Price = p.Price!.Value,
                IsForRent = p.IsForRent,
                IsForSale = p.IsForSale,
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
                Area = property.Area,
                Description = property.Description,
                Type = property.Type,
                Location = property.Location,
                Owner = property.Owner,
                Price = property.Price!.Value,
                IsForRent = property.IsForRent,
                IsForSale = property.IsForSale,
            };
        }

        public async Task AddPropertyAsync(Models.Property propertyModel)
        {
            var property = new Data.Property
            {
                Name = propertyModel.Name,
                Area = propertyModel.Area,
                Description = propertyModel.Description,
                Type = propertyModel.Type,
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
            property.Type = propertyModel.Type;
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

        public List<string> GetPropertyAreas()
        {
            return new List<string>
                {
                    "Бургас",
                    "Варна",
                    "Велико Търново",
                    "Видин",
                    "Враца",
                    "Габрово",
                    "Добрич",
                    "Кърджали",
                    "Кюстендил",
                    "Ловеч",
                    "Монтана",
                    "Пазарджик",
                    "Перник",
                    "Плевен",
                    "Пловдив",
                    "Разград",
                    "Русе",
                    "Силистра",
                    "Сливен",
                    "Смолян",
                    "София",
                    "Стара Загора",
                    "Търговище",
                    "Хасково",
                    "Шумен",
                    "Ямбол",
                };
        }
    }