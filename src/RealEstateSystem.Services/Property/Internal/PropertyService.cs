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
    private readonly IMapper mapper;

    public PropertyService(RealEstateDbContext context, IMapper mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public IEnumerable<PropertyDTO> GetAllProperties()
    {
        var properties = this.context.Properties.ToList();
        return this.mapper.Map<IEnumerable<PropertyDTO>>(properties);
    }

    public PropertyDTO GetPropertyById(int id)
    {
        var property = this.context.Properties.Find(id);
        return this.mapper.Map<PropertyDTO>(property);
    }

    public void AddProperty(PropertyDTO propertyDTO)
    {
        var property = this.mapper.Map<Data.Property>(propertyDTO);
        this.context.Properties.Add(property);
        this.context.SaveChanges();
    }

    public void UpdateProperty(PropertyDTO propertyDTO)
    {
        var property = this.mapper.Map<Data.Property>(propertyDTO);
        this.context.Properties.Update(property);
        this.context.SaveChanges();
    }

    public void DeleteProperty(int id)
    {
        var property = this.context.Properties.Find(id);
        if (property != null)
        {
            this.context.Properties.Remove(property);
            this.context.SaveChanges();
        }
    }
}