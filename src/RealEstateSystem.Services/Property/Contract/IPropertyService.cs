using System.Collections.Generic;
using System.Threading.Tasks;
using RealEstateSystem.Services.DTOs;

namespace RealEstateSystem.Services.Property.Contract;

public interface IPropertyService
{
    Task<IEnumerable<PropertyDto>> GetAllPropertiesAsync();
    Task<PropertyDto> GetPropertyByIdAsync(int id);
    Task AddPropertyAsync(PropertyDto propertyDto);
}