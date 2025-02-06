using System.Collections.Generic;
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

    public async Task<IEnumerable<PropertyDto>> GetAllPropertiesAsync()
    {
        var properties = await this.context.Properties.ToListAsync();
        return this.mapper.Map<IEnumerable<PropertyDto>>(properties);
    }

    public async Task<PropertyDto> GetPropertyByIdAsync(int id)
    {
        var property = await this.context.Properties.FindAsync(id);
        return this.mapper.Map<PropertyDto>(property);
    }

    public async Task AddPropertyAsync(PropertyDto propertyDto)
    {
        var property = this.mapper.Map<Data.Property>(propertyDto);
        this.context.Properties.Add(property);
        await this.context.SaveChangesAsync();
    }
}