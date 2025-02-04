using System.Collections.Generic;
using System.Threading.Tasks;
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

    public async Task<IEnumerable<PropertyViewModel>> GetAllPropertiesAsync()
    {
        return await this.context.Properties
            .Select(p => new PropertyViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Location = p.Location,
                Price = p.Price,
                PropertyType = p.PropertyType,
                Status = p.Status,
            }).ToListAsync();
    }

    public async Task<PropertyViewModel> GetPropertyByIdAsync(int id)
    {
        var property = await this.context.Properties.FindAsync(id);
        if (property == null) return null;

        return new PropertyViewModel
        {
            Id = property.Id,
            Title = property.Title,
            Location = property.Location,
            Price = property.Price,
            PropertyType = property.PropertyType,
            Status = property.Status,
        };
    }

    public async Task AddPropertyAsync(PropertyViewModel propertyViewModel)
    {
        var property = new Property
        {
            Title = propertyViewModel.Title,
            Location = propertyViewModel.Location,
            Price = propertyViewModel.Price,
            PropertyType = propertyViewModel.PropertyType,
            Status = propertyViewModel.Status,
        };

        this.context.Properties.Add(property);
        await this.context.SaveChangesAsync();
    }

    public async Task UpdatePropertyAsync(PropertyViewModel propertyViewModel)
    {
        var property = await this.context.Properties.FindAsync(propertyViewModel.Id);
        if (property == null) return;

        property.Title = propertyViewModel.Title;
        property.Location = propertyViewModel.Location;
        property.Price = propertyViewModel.Price;
        property.PropertyType = propertyViewModel.PropertyType;
        property.Status = propertyViewModel.Status;

        this.context.Properties.Update(property);
        await this.context.SaveChangesAsync();
    }

    public async Task DeletePropertyAsync(int id)
    {
        var property = await this.context.Properties.FindAsync(id);
        if (property == null) return;

        this.context.Properties.Remove(property);
        await this.context.SaveChangesAsync();
    }
}