using System.Collections.Generic;
using System.Threading.Tasks;
using RealEstateSystem.Services.DTOs;

namespace RealEstateSystem.Services.Property.Contract;

public interface IPropertyService
{
    Task<IEnumerable<PropertyDTO>> GetAllPropertiesAsync();
    Task<PropertyDTO?> GetPropertyByIdAsync(int id);
    Task AddPropertyAsync(PropertyDTO propertyDTO);
    Task UpdatePropertyAsync(PropertyDTO propertyDTO);
    Task DeletePropertyAsync(int id);
}